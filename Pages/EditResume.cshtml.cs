using System.Security.Claims;
using dagomyswebapp.Data;
using dagomyswebapp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace dagomyswebapp.Pages;

[Authorize]
public class EditResumeModel : PageModel
{
    private readonly ApplicationDBContext _context;

    public EditResumeModel(ApplicationDBContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Student Resume { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.id == id);

        if (student == null)
        {
            return NotFound();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId) || student.UserId != userId)
        {
            return Forbid();
        }

        Resume = new Student
        {
            id = student.id,
            First_Name = student.First_Name,
            Middle_Name = student.Middle_Name,
            Last_Name = student.Last_Name == "-" ? "" : student.Last_Name,
            Phone = student.Phone,
            Email = student.Email,
            BirthDate = student.BirthDate,
            City = student.City,
            Speciality = student.Speciality,
            StudyFormat = student.StudyFormat,
            Languages = student.Languages ?? new List<string>(),
            MainLanguage = student.MainLanguage,
            Technologies = student.Technologies ?? new List<string>(),
            About = student.About
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.id == id);

        if (student == null)
        {
            return NotFound();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId) || student.UserId != userId)
        {
            return Forbid();
        }

        ModelState.Remove("Resume.UserId");
        ModelState.Remove("Resume.User");

        if (!ModelState.IsValid)
        {
            return Page();
        }

        student.First_Name = Resume.First_Name;
        student.Middle_Name = Resume.Middle_Name;
        student.Last_Name = string.IsNullOrWhiteSpace(Resume.Last_Name) ? "-" : Resume.Last_Name;
        student.Phone = Resume.Phone;
        student.Email = Resume.Email;
        student.BirthDate = Resume.BirthDate;
        student.City = Resume.City;
        student.Speciality = Resume.Speciality;
        student.StudyFormat = Resume.StudyFormat;
        student.Languages = Resume.Languages ?? new List<string>();
        student.MainLanguage = Resume.MainLanguage;
        student.Technologies = Resume.Technologies ?? new List<string>();
        student.About = Resume.About;

        await _context.SaveChangesAsync();

        return RedirectToPage("/Resume", new { id = student.id });
    }
}