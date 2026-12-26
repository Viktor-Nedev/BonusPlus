using BonusPlus.Common.Validation;
using BonusPlus.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace BonusPlus.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public LoginModel(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public string? ReturnUrl { get; set; }

        public class InputModel
        {
            [Display(Name = "Имейл")]
            [Required(ErrorMessage = ValidationRules.Required)]
            [RegularExpression(ValidationRules.EmailPattern, ErrorMessage = ValidationRules.EmailMessage)]
            public string Email { get; set; } = string.Empty;

            [Display(Name = "Парола")]
            [Required(ErrorMessage = ValidationRules.Required)]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;

            [Display(Name = "Запомни ме")]
            public bool RememberMe { get; set; }
        }

        public IActionResult OnGet(string? returnUrl = null)
        {
            if (_signInManager.IsSignedIn(User))
                return LocalRedirect("~/");

            ReturnUrl = returnUrl;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            ReturnUrl = returnUrl;
            if (!ModelState.IsValid)
                return Page();

            // Неактивен профил: съобщението се показва само при вярна парола,
            // за да не може външен човек да проверява кои имейли съществуват.
            ApplicationUser? user = await _userManager.FindByEmailAsync(Input.Email);
            if (user != null && !user.IsActive && await _userManager.CheckPasswordAsync(user, Input.Password))
            {
                ModelState.AddModelError(string.Empty, "Профилът ви не е активен. Администраторът трябва да го активира.");
                return Page();
            }

            // lockoutOnFailure: след 5 грешни опита профилът се заключва за 5 минути.
            var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: true);
            if (result.Succeeded)
                return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "~/");

            ModelState.AddModelError(string.Empty, result.IsLockedOut
                ? "Твърде много грешни опити. Опитайте отново след 5 минути."
                : "Грешен имейл или парола.");
            return Page();
        }
    }
}
