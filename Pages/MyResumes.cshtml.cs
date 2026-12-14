using System.Security.Claims;
using dagomyswebapp.Data;
using dagomyswebapp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace dagomyswebapp.Pages;

[Authorize]
public class MyResumesModel : PageModel
{
    private readonly ApplicationDBContext _context;

    public MyResumesModel(ApplicationDBContext context)
    {
        _context = context;
    }

    public List<Student> Students { get; set; } = new();

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }

        Students = await _context.Students
            .AsNoTracking()
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.id)
            .ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }

        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.id == id && s.UserId == userId);

        if (student != null)
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            StatusMessage = "Резюме успешно удалено.";
        }

        return RedirectToPage();
    }
}