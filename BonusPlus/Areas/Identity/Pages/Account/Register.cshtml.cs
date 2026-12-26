using BonusPlus.Common.Constants;
using BonusPlus.Common.Enums;
using BonusPlus.Common.Validation;
using BonusPlus.Data.Entities;
using BonusPlus.ViewModels.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace BonusPlus.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public RegisterModel(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        // Името, фамилията и телефонът идват от PersonViewModel.
        public class InputModel : PersonViewModel
        {
            [Display(Name = "Имейл")]
            [Required(ErrorMessage = ValidationRules.Required)]
            [StringLength(100, ErrorMessage = ValidationRules.MaxLength)]
            [RegularExpression(ValidationRules.EmailPattern, ErrorMessage = ValidationRules.EmailMessage)]
            public string Email { get; set; } = string.Empty;

            [Display(Name = "Отдел")]
            [Required(ErrorMessage = ValidationRules.Required)]
            [EnumDataType(typeof(Department), ErrorMessage = "Изберете отдел от списъка.")]
            public Department? Department { get; set; }

            [Display(Name = "Парола")]
            [Required(ErrorMessage = ValidationRules.Required)]
            [StringLength(100, MinimumLength = 6, ErrorMessage = ValidationRules.Length)]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;

            [Display(Name = "Повторете паролата")]
            [Required(ErrorMessage = ValidationRules.Required)]
            [DataType(DataType.Password)]
            [Compare(nameof(Password), ErrorMessage = "Двете пароли не съвпадат.")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public IActionResult OnGet()
        {
            if (User.Identity?.IsAuthenticated == true)
                return LocalRedirect("~/");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            // Всеки нов потребител е служител и чака администраторът да го активира.
            var user = new ApplicationUser
            {
                UserName = Input.Email,
                Email = Input.Email,
                PhoneNumber = Input.PhoneNumber,
                FirstName = Input.FirstName.Trim(),
                LastName = Input.LastName.Trim(),
                Department = Input.Department!.Value,
                IsActive = false,
            };

            IdentityResult result = await _userManager.CreateAsync(user, Input.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, RoleNames.Employee);
                TempData["success"] = "Регистрацията е успешна! Ще можете да влезете, след като администраторът активира профила ви.";
                return RedirectToPage("./Login");
            }

            // Потребителското име е същото като имейла, затова грешката за него е излишна.
            foreach (IdentityError error in result.Errors.Where(e => e.Code != "DuplicateUserName"))
                ModelState.AddModelError(string.Empty, error.Description);

            return Page();
        }
    }
}
