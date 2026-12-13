using HeistNaku.Models;
using HeistNaku.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HeistNaku.Controllers;

public class LeaderboardController : Controller
{
    private readonly ILeaderboardService _leaderboardService;

    private readonly UserManager<ApplicationUser> _userManager;

    public LeaderboardController(
        ILeaderboardService leaderboardService,
        UserManager<ApplicationUser> userManager)
    {
        _leaderboardService = leaderboardService;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        string? currentUserId =
            _userManager.GetUserId(User);

        var rankings = await _leaderboardService
            .GetRankingsAsync(currentUserId);

        return View(rankings);
    }
}