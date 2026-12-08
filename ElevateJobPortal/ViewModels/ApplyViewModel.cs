using System.ComponentModel.DataAnnotations;

namespace ElevateJobPortal.ViewModels;

public class ApplyViewModel
{
    public int JobId { get; set; }

    [Required, StringLength(2000, MinimumLength = 20,
        ErrorMessage = "Please write between 20 and 2000 characters.")]
    [Display(Name = "Cover letter")]
    public string CoverLetter { get; set; } = string.Empty;
}