using HomeLab.Data;
using HomeLab.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HomeLab.Controllers;

public class CatalogController(HomeLabContext database) : Controller
{
    public async Task<IActionResult> Index(string? search, int? category, CancellationToken cancellationToken)
    {
        search = search?.Trim();
        var query = database.Services.AsNoTracking();
        if (!string.IsNullOrEmpty(search))
            query = query.Where(s => s.Name.Contains(search) || s.Purpose.Contains(search));
        if (category.HasValue)
            query = query.Where(s => s.ServiceCategoryId == category);

        var services = await query.Include(s => s.Category)
            .Include(s => s.Notes.OrderBy(link => link.FieldNoteId)).ThenInclude(link => link.Note)
            .OrderBy(s => s.Name).ToListAsync(cancellationToken);
        var categories = await database.Categories.AsNoTracking()
            .OrderBy(c => c.Name).ToListAsync(cancellationToken);
        return View(new CatalogPage(search, category, categories, services));
    }
}
