using ElevateJobPortal.Data;
using ElevateJobPortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElevateJobPortal.Controllers;

[Authorize(Roles = "Company")]
public class JobsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public JobsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // Finds the signed-in company's profile, creating it on first use
    private async Task<Company> GetOrCreateMyCompanyAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        var company = await _db.Companies.FirstOrDefaultAsync(c => c.UserId == user!.Id);
        if (company == null)
        {
            company = new Company { UserId = user!.Id, Name = user.FullName };
            _db.Companies.Add(company);
            await _db.SaveChangesAsync();
        }
        return company;
    }

    // A company can only reach its own jobs
    private async Task<Job?> GetMyJobAsync(int id)
    {
        var company = await GetOrCreateMyCompanyAsync();
        return await _db.Jobs.FirstOrDefaultAsync(j => j.Id == id && j.CompanyId == company.Id);
    }

    public async Task<IActionResult> MyJobs()
    {
        var company = await GetOrCreateMyCompanyAsync();
        var jobs = await _db.Jobs
            .Where(j => j.CompanyId == company.Id)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync();
        return View(jobs);
    }

    [HttpGet]
    public IActionResult Create() => View(new Job());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Title,Description,Location,JobType,SalaryMin,SalaryMax,Deadline,IsActive")] Job model)
    {
        if (!ModelState.IsValid) return View(model);

        var company = await GetOrCreateMyCompanyAsync();
        model.CompanyId = company.Id;
        model.CreatedAt = DateTime.UtcNow;
        _db.Jobs.Add(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(MyJobs));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var job = await GetMyJobAsync(id);
        if (job == null) return NotFound();
        return View(job);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind("Title,Description,Location,JobType,SalaryMin,SalaryMax,Deadline,IsActive")] Job model)
    {
        var job = await GetMyJobAsync(id);
        if (job == null) return NotFound();
        if (!ModelState.IsValid) { model.Id = id; return View(model); }

        job.Title = model.Title;
        job.Description = model.Description;
        job.Location = model.Location;
        job.JobType = model.JobType;
        job.SalaryMin = model.SalaryMin;
        job.SalaryMax = model.SalaryMax;
        job.Deadline = model.Deadline;
        job.IsActive = model.IsActive;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(MyJobs));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var job = await GetMyJobAsync(id);
        if (job == null) return NotFound();
        return View(job);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var job = await GetMyJobAsync(id);
        if (job == null) return NotFound();
        _db.Jobs.Remove(job);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(MyJobs));
    }
}