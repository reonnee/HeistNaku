using System.ComponentModel.DataAnnotations;

namespace HeistNaku.ViewModels;

public class ProfileViewModel
{
    [Required(ErrorMessage = "Username is required.")]
    [StringLength(30, MinimumLength = 3)]
    [Display(Name = "Username")]
    public string DisplayName { get; set; } = "";

    public string Email { get; set; } = "";

    public int TotalGames { get; set; }

    public int BestScore { get; set; }

    public int TotalPuzzlesSolved { get; set; }

    public int TotalBonusNodes { get; set; }

    public int TotalPenaltyNodes { get; set; }
}