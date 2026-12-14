
using HeistNaku.Data;
using HeistNaku.Models;
using HeistNaku.Services;
using HeistNaku.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeistNaku.Controllers;

[Authorize]
public class GameController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IGameService _gameService;

    public GameController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IGameService gameService)
    {
        _context = context;
        _userManager = userManager;
        _gameService = gameService;
    }

    // GAME LOBBY

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Index()
    {
        return View();
    }

    // CREATE NEW GAME

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Start()
    {
        string userId = _userManager.GetUserId(User)!;

        var game = _gameService.CreateGame(userId);

        _context.GameRuns.Add(game);

        await _context.SaveChangesAsync();

        return RedirectToAction(
            nameof(Play),
            new { id = game.Id });
    }

    // OPEN GAME INTERFACE

    [HttpGet]
    public async Task<IActionResult> Play(int id)
    {
        var game = await FindOwnedGame(id);

        if (game == null)
            return NotFound();

        return View(game.Id);
    }

    // RETRIEVE CURRENT GAME STATE

    [HttpGet]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> State(int id)
    {
        var game = await FindOwnedGame(id);

        if (game == null)
            return NotFound();

        return Json(new
        {
            state = BuildViewModel(game)
        });
    }

    // PROCESS MOVEMENT

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Move(
        int id,
        Guid nodeId,
        Guid currentNodeId)
    {
        if (nodeId == Guid.Empty ||
            currentNodeId == Guid.Empty)
        {
            return Task.FromResult<IActionResult>(
                BadRequest());
        }

        return ChangeGame(id, game =>
        {
            if (game.CurrentNodeId != currentNodeId)
            {
                throw new InvalidOperationException(
                    "Your game state has changed.");
            }

            _gameService.Move(game, nodeId);
        });
    }

    // PROCESS PUZZLE ANSWER

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Answer(
        int id,
        Guid nodeId,
        int? answer)
    {
        if (!answer.HasValue ||
            nodeId == Guid.Empty)
        {
            return Task.FromResult<IActionResult>(
                BadRequest());
        }

        return ChangeGame(id, game =>
        {
            _gameService.AnswerPuzzle(
                game,
                nodeId,
                answer.Value);
        });
    }

    // FINALIZE EXPIRED GAME

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Finish(int id)
    {
        return ChangeGame(id, game =>
        {
            _gameService.FinishIfExpired(game);
        });
    }

    // FIND GAME OWNED BY THE CURRENT PLAYER

    private async Task<GameRun?> FindOwnedGame(int id)
    {
        string userId = _userManager.GetUserId(User)!;

        return await _context.GameRuns
            .FirstOrDefaultAsync(g =>
                g.Id == id &&
                g.UserId == userId);
    }

    // PROCESS AND SAVE GAME ACTIONS

    private async Task<IActionResult> ChangeGame(
        int id,
        Action<GameRun> action)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var game = await FindOwnedGame(id);

        if (game == null)
            return NotFound();

        try
        {
            _gameService.FinishIfExpired(game);

            if (!game.IsOver(DateTimeOffset.UtcNow))
            {
                action(game);
            }

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return await ReloadState(
                id,
                409,
                "Game state changed. Resynchronized.");
        }
        catch (InvalidOperationException)
        {
            return await ReloadState(
                id,
                400,
                "Invalid or outdated game action.");
        }

        return Json(new
        {
            state = BuildViewModel(game)
        });
    }

    // RECOVER FROM INVALID OR CONFLICTING REQUESTS

    private async Task<IActionResult> ReloadState(
        int id,
        int statusCode,
        string message)
    {
        _context.ChangeTracker.Clear();

        var game = await FindOwnedGame(id);

        if (game == null)
            return NotFound();

        return StatusCode(statusCode, new
        {
            state = BuildViewModel(game),
            message
        });
    }

    // CONVERT DATABASE MODEL INTO SAFE BROWSER DATA


    private GameViewModel BuildViewModel(GameRun game)
    {
        var now = DateTimeOffset.UtcNow;

        bool isOver = game.IsOver(now);

        var nodes = _gameService.GetNetwork(game);

        bool hasPuzzle =
            !isOver && game.PuzzleQuestion != null;

        bool isMemoryPuzzle =
            hasPuzzle && game.PuzzleType == "Memory";

        long revealRemaining = 0;

        if (isMemoryPuzzle &&
            game.PuzzleRevealUntilUtc.HasValue)
        {
            revealRemaining = (long)Math.Ceiling(
                Math.Max(
                    0,
                    (game.PuzzleRevealUntilUtc.Value - now)
                        .TotalMilliseconds
                )
            );
        }

        return new GameViewModel
        {
            Id = game.Id,

            Score = game.Score,

            CurrentNodeId = game.CurrentNodeId,

            RemainingMilliseconds = (long)Math.Ceiling(
                game.GetRemainingSeconds(now) * 1000),

            IsOver = isOver,

            IsFinalized = game.FinishedAtUtc.HasValue,

            PuzzleQuestion = hasPuzzle
                ? game.PuzzleQuestion
                : null,

            PuzzleType = hasPuzzle
                ? game.PuzzleType ?? "Math"
                : null,

            MemoryCode =
                isMemoryPuzzle && revealRemaining > 0

                ? game.PuzzleAnswer?.ToString()

                : null,

            MemoryRevealRemainingMilliseconds =
                revealRemaining,

            BonusNodesVisited = game.BonusNodesVisited,

            PenaltyNodesVisited = game.PenaltyNodesVisited,

            PuzzlesSolved = game.PuzzlesSolved,

            AvailableNodeIds = _gameService
                .GetAvailableNodes(game)
                .Select(n => n.Id)
                .ToList(),

            Nodes = nodes.Select(n => new NodeViewModel
            {
                Id = n.Id,

                X = n.X,

                Y = n.Y,

                Type = n.Type.ToString(),

                IsVisited = n.IsVisited,

                ConnectedNodeIds = n.ConnectedNodeIds

            }).ToList()
        };
    }

}
