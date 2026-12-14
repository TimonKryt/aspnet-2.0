using dagomyswebapp.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using dagomyswebapp.Data;

namespace dagomyswebapp.Pages;

public class ResumesModel : PageModel
{
    private readonly ApplicationDBContext _context;
    public ResumesModel(ApplicationDBContext context)
    {
        _context = context;
    }
    public List<Student> Students { get; set; } = new();
    public List<string?> Specialities { get; set; } = new();
    public string Search { get; set; } = "";
    public string SpecialityFilter { get; set; } = "";
    public async Task OnGetAsync(string? search, string? specialityFilter)
    {
        var allStudents = await _context.Students.AsNoTracking().ToListAsync();
        Search = search?.Trim() ?? "";
        SpecialityFilter = specialityFilter ?? "";
        Specialities = allStudents
            .Select(student => student.Speciality)
            .Where(speciality => !string.IsNullOrWhiteSpace(speciality))
            .Distinct()
            .OrderBy(speciality => speciality)
            .ToList();
            
        var filteredStudents = allStudents.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            filteredStudents = filteredStudents.Where(student =>
                (student.First_Name != null && student.First_Name.Contains(Search, StringComparison.OrdinalIgnoreCase)) ||
                (student.Middle_Name != null && student.Middle_Name.Contains(Search, StringComparison.OrdinalIgnoreCase)) ||
                (student.Last_Name != null && student.Last_Name.Contains(Search, StringComparison.OrdinalIgnoreCase)));
        }

        if (!string.IsNullOrWhiteSpace(SpecialityFilter))
        {
            filteredStudents = filteredStudents
                .Where(student => student.Speciality == specialityFilter);
        }
        Students = filteredStudents.ToList();
    }
}
