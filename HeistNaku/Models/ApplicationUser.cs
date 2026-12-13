using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace HeistNaku.Models;

public class ApplicationUser : IdentityUser
{
    [MaxLength(30)]
    public string DisplayName { get; set; } = "";

    public ICollection<GameRun> GameRuns { get; set; }
        = new List<GameRun>();
}