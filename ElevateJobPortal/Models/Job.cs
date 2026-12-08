using System.ComponentModel.DataAnnotations;

namespace ElevateJobPortal.Models;

public class Job
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public Company? Company { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Location { get; set; } = string.Empty;

    [Required, StringLength(20)]
    [Display(Name = "Job type")]
    public string JobType { get; set; } = "Full-time";

    [Display(Name = "Minimum salary")]
    public decimal? SalaryMin { get; set; }

    [Display(Name = "Maximum salary")]
    public decimal? SalaryMax { get; set; }

    [DataType(DataType.Date)]
    public DateTime Deadline { get; set; } = DateTime.Today.AddDays(30);

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}