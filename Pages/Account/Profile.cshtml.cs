using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using dagomyswebapp.Data;
using dagomyswebapp.Models;

namespace dagomyswebapp.Pages.Account;

[Authorize]
public class ProfileModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ApplicationDBContext _context;

    public ProfileModel(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ApplicationDBContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
    }

    [BindProperty]
    public ProfileInputModel ProfileInput { get; set; } = new();

    [BindProperty]
    public PasswordInputModel PasswordInput { get; set; } = new();

    public int ResumesCount { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    public class ProfileInputModel
    {
        [Required(ErrorMessage = "Введите Email.")]
        [EmailAddress(ErrorMessage = "Некорректный формат Email.")]
        public string Email { get; set; } = "";

        [Phone(ErrorMessage = "Некорректный номер телефона.")]
        public string? PhoneNumber { get; set; }
    }

    public class PasswordInputModel
    {
        [Required(ErrorMessage = "Введите текущий пароль.")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = "";

        [Required(ErrorMessage = "Введите новый пароль.")]
        [MinLength(8, ErrorMessage = "Пароль должен содержать минимум 8 символов.")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = "";

        [Required(ErrorMessage = "Повторите новый пароль.")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Пароли не совпадают.")]
        public string ConfirmPassword { get; set; } = "";
    }

    private async Task LoadUserDataAsync(ApplicationUser user)
    {
        ProfileInput = new ProfileInputModel
        {
            Email = user.Email ?? "",
            PhoneNumber = user.PhoneNumber
        };

        ResumesCount = await _context.Students
            .AsNoTracking()
            .CountAsync(s => s.UserId == user.Id);
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToPage("/Account/Login");
        }

        await LoadUserDataAsync(user);
        return Page();
    }

    public async Task<IActionResult> OnPostUpdateProfileAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToPage("/Account/Login");
        }

        ModelState.Clear();
        if (!TryValidateModel(ProfileInput, nameof(ProfileInput)))
        {
            ResumesCount = await _context.Students
                .AsNoTracking()
                .CountAsync(s => s.UserId == user.Id);
            return Page();
        }

        if (ProfileInput.Email != user.Email)
        {
            var setEmailResult = await _userManager.SetEmailAsync(user, ProfileInput.Email);
            if (!setEmailResult.Succeeded)
            {
                foreach (var error in setEmailResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                await LoadUserDataAsync(user);
                return Page();
            }

            // В проекте UserName совпадает с Email (см. Register.cshtml.cs)
            var setUserNameResult = await _userManager.SetUserNameAsync(user, ProfileInput.Email);
            if (!setUserNameResult.Succeeded)
            {
                foreach (var error in setUserNameResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                await LoadUserDataAsync(user);
                return Page();
            }
        }

        if (ProfileInput.PhoneNumber != user.PhoneNumber)
        {
            var setPhoneResult = await _userManager.SetPhoneNumberAsync(user, ProfileInput.PhoneNumber);
            if (!setPhoneResult.Succeeded)
            {
                foreach (var error in setPhoneResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                await LoadUserDataAsync(user);
                return Page();
            }
        }

        await _signInManager.RefreshSignInAsync(user);
        StatusMessage = "Данные профиля успешно обновлены.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostChangePasswordAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToPage("/Account/Login");
        }

        ModelState.Clear();
        if (!TryValidateModel(PasswordInput, nameof(PasswordInput)))
        {
            await LoadUserDataAsync(user);
            return Page();
        }

        var changePasswordResult = await _userManager.ChangePasswordAsync(
            user,
            PasswordInput.CurrentPassword,
            PasswordInput.NewPassword);

        if (!changePasswordResult.Succeeded)
        {
            foreach (var error in changePasswordResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            await LoadUserDataAsync(user);
            return Page();
        }

        await _signInManager.RefreshSignInAsync(user);
        StatusMessage = "Пароль успешно изменён.";
        return RedirectToPage();
    }
}