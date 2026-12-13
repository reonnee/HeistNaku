
using HeistNaku.Data;
using HeistNaku.Models;
using HeistNaku.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace HeistNaku.Controllers;

[Authorize]
public class HistoryController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public HistoryController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // READ: ALL OWNED GAME RECORDS

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        string userId = _userManager.GetUserId(User)!;

        var now = DateTimeOffset.UtcNow;

        var games = await _context.GameRuns
            .AsNoTracking()

            .Where(g => g.UserId == userId)

            .OrderByDescending(g => g.StartedAtUtc)

            .Select(g => new GameHistoryViewModel
            {
                Id = g.Id,

                Score = g.Score,

                StartedAtUtc = g.StartedAtUtc,

                IsOver = g.FinishedAtUtc != null ||
                         g.DeadlineUtc <= now,

                BonusNodesVisited = g.BonusNodesVisited,

                PenaltyNodesVisited = g.PenaltyNodesVisited,

                PuzzlesSolved = g.PuzzlesSolved

            }).ToListAsync();

        return View(games);
    }

    // READ: INDIVIDUAL GAME SNAPSHOT

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        string userId = _userManager.GetUserId(User)!;

        var game = await _context.GameRuns
            .AsNoTracking()
            .FirstOrDefaultAsync(g =>
                g.Id == id &&
                g.UserId == userId);

        if (game == null)
            return NotFound();

        if (!game.IsOver(DateTimeOffset.UtcNow))
        {
            return RedirectToAction(
                "Play", "Game", new { id });
        }

        var finished =
            game.FinishedAtUtc ?? game.DeadlineUtc;

        var snapshot = new GameSnapshotViewModel
        {
            Id = game.Id,

            Score = game.Score,

            StartedAtUtc = game.StartedAtUtc,

            FinishedAtUtc = finished,

            BonusNodesVisited = game.BonusNodesVisited,

            PenaltyNodesVisited = game.PenaltyNodesVisited,

            PuzzlesSolved = game.PuzzlesSolved,

            DurationSeconds = Math.Max(
                0,
                (finished - game.StartedAtUtc).TotalSeconds
            ),

            ReplaySteps = ParseReplay(game.Path)
        };

        return View(snapshot);
    }

    // DELETE: COMPLETED GAME RECORD

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        string userId = _userManager.GetUserId(User)!;

        var game = await _context.GameRuns
            .FirstOrDefaultAsync(g =>
                g.Id == id &&
                g.UserId == userId);

        if (game == null)
            return NotFound();

        // Prevent deletion while a game is active.
        if (!game.IsOver(DateTimeOffset.UtcNow))
        {
            TempData["Error"] =
                "You cannot delete an active game.";

            return RedirectToAction(nameof(Index));
        }

        _context.GameRuns.Remove(game);

        try
        {
            await _context.SaveChangesAsync();

            TempData["Success"] =
                $"Game #{id} successfully deleted.";
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Error"] =
                "The game record changed. Please try again.";
        }

        return RedirectToAction(nameof(Index));
    }

    // RECONSTRUCT MOVEMENT HISTORY

    private List<ReplayStep> ParseReplay(string path)
    {
        var steps = new List<ReplayStep>();

        var matches = Regex.Matches(
            path,
            @"(?<type>Source|Normal|Bonus|Penalty)\s*\((?<x>\d+),\s*(?<y>\d+)\)"
        );

        foreach (Match match in matches)
        {
            steps.Add(new ReplayStep
            {
                Type = match.Groups["type"].Value,

                X = int.Parse(
                    match.Groups["x"].Value),

                Y = int.Parse(
                    match.Groups["y"].Value)
            });
        }

        return steps;
    }
}
