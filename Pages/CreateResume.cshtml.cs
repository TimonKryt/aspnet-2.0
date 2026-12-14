using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using dagomyswebapp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using dagomyswebapp.Data;
using System.Security.Claims;

namespace dagomyswebapp.Pages;

[Authorize]
public class CreateResumeModel : PageModel
{
    private readonly ApplicationDBContext _context;
    public CreateResumeModel(ApplicationDBContext context)
    {
        _context = context;
    }
    [BindProperty]
    public string First_Name { get; set; } = "";

    [BindProperty]
    public string Middle_Name { get; set; } = "";

    [BindProperty]
    public string? Last_Name { get; set; }

    [BindProperty]
    public string Phone { get; set; } = "";

    [BindProperty]
    public string Email { get; set; } = "";

    [BindProperty]
    public DateTime? BirthDate { get; set; }

    [BindProperty]
    public string? City { get; set; }

    [BindProperty]
    public string? Speciality { get; set; }

    [BindProperty]
    public string? StudyFormat { get; set; }

    [BindProperty]
    public List<string> Languages { get; set; } = new();

    [BindProperty]
    public string? MainLanguage { get; set; }

    [BindProperty]
    public List<string> Technologies { get; set; } = new();

    [BindProperty]
    public string? About { get; set; }

    // Статический список студентов, к которому обращается Resumes.cshtml.cs
    public static List<Student> Students { get; set; } = new();

    public string? Message { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Получаем текущего пользователя
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _context.Users.FindAsync(userId);

        if (user == null)
        {
            return Unauthorized();
        }

        Last_Name = string.IsNullOrWhiteSpace(Last_Name) ? "-" : Last_Name;

        var student = new Student
        {
            First_Name = First_Name,
            Middle_Name = Middle_Name,
            Last_Name = Last_Name,
            Phone = Phone,
            Email = Email,
            BirthDate = BirthDate,
            City = City,
            Speciality = Speciality,
            StudyFormat = StudyFormat,
            Languages = Languages,
            MainLanguage = MainLanguage,
            Technologies = Technologies,
            About = About,
            UserId = user.Id // Связываем студента с текущим пользователем
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        return new JsonResult(student);
    }

    public async Task<IActionResult> OnGetStudentsAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var students = await _context.Students.AsNoTracking().ToListAsync();

        // isOwner нужен странице, чтобы показать кнопку «Удалить» только у своих анкет
        return new JsonResult(students.Select(student => new
        {
            student.id,
            student.First_Name,
            student.Middle_Name,
            student.Last_Name,
            student.Phone,
            student.Email,
            student.BirthDate,
            student.City,
            student.Speciality,
            student.StudyFormat,
            student.Languages,
            student.MainLanguage,
            student.Technologies,
            student.About,
            isOwner = student.UserId == userId
        }));
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
        {
            return Unauthorized();
        }

        // Удалять можно только свою анкету
        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.id == id && s.UserId == userId);
        if (student == null)
        {
            return new JsonResult(new
            {
                success = false,
                message = "Студент не найден"
            });
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();

        return new JsonResult(new
        {
            success = true
        });
    }

    // public IActionResult OnPost()
    // {
    //     Last_Name = string.IsNullOrWhiteSpace(Last_Name) ? "-" : Last_Name;

    //     var student = new Student
    //     {
    //         // Если в вашей модели Student свойство называется Id с большой буквы, укажите Id
    //         id = Students.Any() ? Students.Max(x => x.id) + 1 : 1,
    //         First_Name = First_Name,
    //         Middle_Name = Middle_Name,
    //         Last_Name = Last_Name,
    //         Phone = Phone,
    //         Email = Email,
    //         BirthDate = BirthDate,
    //         City = City,
    //         Speciality = Speciality,
    //         StudyFormat = StudyFormat,
    //         Languages = Languages,
    //         MainLanguage = MainLanguage,
    //         Technologies = Technologies,
    //         About = About
    //     };

    //     Students.Add(student);

    //     return new JsonResult(student);
    // }

//     public IActionResult OnGetStudents()
//     {
//         return new JsonResult(Students);
//     }

//     public IActionResult OnPostDelete(int id)
//     {
//         var student = Students.FirstOrDefault(x => x.id == id);
//         if (student == null)
//         {
//             return new JsonResult(new
//             {
//                 success = false,
//                 message = "Студент не найден"
//             });
//         }

//         Students.Remove(student);

//         return new JsonResult(new
//         {
//             success = true
//         });
//     }
}