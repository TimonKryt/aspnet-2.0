using System.Security.Claims;
using dagomyswebapp.Data;
using dagomyswebapp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace dagomyswebapp.Pages;

public class ResumeModel : PageModel
{
    private readonly ApplicationDBContext _context;

    public ResumeModel(ApplicationDBContext context)
    {
        _context = context;
    }

    public Student? Resume { get; set; }
    public bool IsOwner { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Resume = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(student => student.id == id);

        if (Resume == null)
        {
            return NotFound();
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        IsOwner = !string.IsNullOrEmpty(currentUserId) && Resume.UserId == currentUserId;

        return Page();
    }
}