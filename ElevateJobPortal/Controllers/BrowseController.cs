using ElevateJobPortal.Data;
using ElevateJobPortal.Models;
using ElevateJobPortal.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElevateJobPortal.Controllers;

public class BrowseController : Controller
{
    private const int PageSize = 3;   // change to 5 or 10 for a real site
    private readonly ApplicationDbContext _db;

    public BrowseController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(int page = 1)
    {
        var query = _db.Jobs
            .Include(j => j.Company)
            .Where(j => j.IsActive && j.Deadline >= DateTime.Today)
            .OrderByDescending(j => j.CreatedAt);

        var total = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(total / (double)PageSize);
        if (page < 1) page = 1;
        if (totalPages > 0 && page > totalPages) page = totalPages;

        var items = await query
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var model = new PagedResult<Job>
        {
            Items = items,
            Page = page,
            PageSize = PageSize,
            TotalItems = total
        };
        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var job = await _db.Jobs
            .Include(j => j.Company)
            .FirstOrDefaultAsync(j => j.Id == id && j.IsActive);
        if (job == null) return NotFound();
        return View(job);
    }
}