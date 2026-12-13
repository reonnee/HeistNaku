
using HeistNaku.Data;
using HeistNaku.Models;
using HeistNaku.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeistNaku.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    private readonly ApplicationDbContext _context;

    public ProfileController(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    // READ: PLAYER PROFILE

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
            return NotFound();

        var profile = await BuildProfile(user);

        return View(profile);
    }

    // UPDATE: PLAYER USERNAME

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        [Bind("DisplayName")] ProfileViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
            return NotFound();

        model.DisplayName =
            model.DisplayName?.Trim() ?? "";

        if (model.DisplayName.Length < 3 ||
            model.DisplayName.Length > 30)
        {
            ModelState.AddModelError(
                nameof(model.DisplayName),
                "Username must contain 3 to 30 characters."
            );
        }

        if (!ModelState.IsValid)
        {
            var profile = await BuildProfile(user);

            profile.DisplayName = model.DisplayName;

            return View("Index", profile);
        }

        user.DisplayName = model.DisplayName;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    "", error.Description
                );
            }

            var profile = await BuildProfile(user);

            return View("Index", profile);
        }

        TempData["Success"] =
            "Your username has been updated.";

        return RedirectToAction(nameof(Index));
    }

    // RETRIEVE PLAYER STATISTICS

    private async Task<ProfileViewModel> BuildProfile(
        ApplicationUser user)
    {
        var now = DateTimeOffset.UtcNow;

        var stats = await _context.GameRuns

            .AsNoTracking()

            .Where(g =>
                g.UserId == user.Id &&
                (g.FinishedAtUtc != null ||
                 g.DeadlineUtc <= now))

            .GroupBy(g => g.UserId)

            .Select(group => new
            {
                TotalGames = group.Count(),

                BestScore = group.Max(g => g.Score),

                TotalPuzzlesSolved = group.Sum(
                    g => g.PuzzlesSolved),

                TotalBonusNodes = group.Sum(
                    g => g.BonusNodesVisited),

                TotalPenaltyNodes = group.Sum(
                    g => g.PenaltyNodesVisited)
            })

            .FirstOrDefaultAsync();

        return new ProfileViewModel
        {
            DisplayName = user.DisplayName,

            Email = user.Email ?? "",

            TotalGames = stats?.TotalGames ?? 0,

            BestScore = stats?.BestScore ?? 0,

            TotalPuzzlesSolved =
                stats?.TotalPuzzlesSolved ?? 0,

            TotalBonusNodes =
                stats?.TotalBonusNodes ?? 0,

            TotalPenaltyNodes =
                stats?.TotalPenaltyNodes ?? 0
        };
    }
}
