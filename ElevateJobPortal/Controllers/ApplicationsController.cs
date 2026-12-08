using ElevateJobPortal.Data;
using ElevateJobPortal.Models;
using ElevateJobPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElevateJobPortal.Controllers;

[Authorize]
public class ApplicationsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public ApplicationsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    private Task<Job?> FindOpenJobAsync(int jobId) =>
        _db.Jobs.Include(j => j.Company)
            .FirstOrDefaultAsync(j => j.Id == jobId && j.IsActive && j.Deadline >= DateTime.Today);

    // ---------- Job seeker: apply ----------
    [Authorize(Roles = "JobSeeker")]
    [HttpGet]
    public async Task<IActionResult> Apply(int jobId)
    {
        var job = await FindOpenJobAsync(jobId);
        if (job == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        var already = await _db.JobApplications
            .AnyAsync(a => a.JobId == jobId && a.ApplicantId == user!.Id);
        if (already)
        {
            TempData["Message"] = "You have already applied for this job.";
            return RedirectToAction(nameof(My));
        }

        ViewBag.JobTitle = job.Title;
        ViewBag.CompanyName = job.Company?.Name;
        return View(new ApplyViewModel { JobId = job.Id });
    }

    [Authorize(Roles = "JobSeeker")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(ApplyViewModel model)
    {
        var job = await FindOpenJobAsync(model.JobId);
        if (job == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        var already = await _db.JobApplications
            .AnyAsync(a => a.JobId == model.JobId && a.ApplicantId == user!.Id);
        if (already)
        {
            TempData["Message"] = "You have already applied for this job.";
            return RedirectToAction(nameof(My));
        }

        if (!ModelState.IsValid)
        {
            ViewBag.JobTitle = job.Title;
            ViewBag.CompanyName = job.Company?.Name;
            return View(model);
        }

        _db.JobApplications.Add(new JobApplication
        {
            JobId = job.Id,
            ApplicantId = user!.Id,
            CoverLetter = model.CoverLetter,
            AppliedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();

        TempData["Message"] = "Your application was submitted.";
        return RedirectToAction(nameof(My));
    }

    // ---------- Job seeker: my applications ----------
    [Authorize(Roles = "JobSeeker")]
    public async Task<IActionResult> My()
    {
        var user = await _userManager.GetUserAsync(User);
        var apps = await _db.JobApplications
            .Include(a => a.Job).ThenInclude(j => j!.Company)
            .Where(a => a.ApplicantId == user!.Id)
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync();
        return View(apps);
    }

    // ---------- Company: dashboard ----------
    [Authorize(Roles = "Company")]
    public async Task<IActionResult> Dashboard()
    {
        var user = await _userManager.GetUserAsync(User);
        var company = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == user!.Id);

        var apps = company == null
            ? new List<JobApplication>()
            : await _db.JobApplications
                .Include(a => a.Job)
                .Include(a => a.Applicant)
                .Where(a => a.Job!.CompanyId == company.Id)
                .OrderByDescending(a => a.AppliedAt)
                .ToListAsync();

        return View(apps);
    }
}