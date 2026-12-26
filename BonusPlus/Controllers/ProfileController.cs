using BonusPlus.Data.Entities;
using BonusPlus.ViewModels.Profile;
using BonusPlus.ViewModels.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BonusPlus.Controllers
{
    // Всеки влязъл потребител редактира само собствените си данни.
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public ProfileController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IActionResult> Index()
        {
            ApplicationUser user = (await _userManager.GetUserAsync(User))!;
            return View(new PersonViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber ?? string.Empty,
            });
        }

        [HttpPost]
        public async Task<IActionResult> Index(PersonViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            // Имейлът, ролята и отделът се сменят само от администратора.
            ApplicationUser user = (await _userManager.GetUserAsync(User))!;
            user.FirstName = viewModel.FirstName.Trim();
            user.LastName = viewModel.LastName.Trim();
            user.PhoneNumber = viewModel.PhoneNumber;

            IdentityResult result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
                TempData["success"] = "Личните ви данни са записани успешно!";
            else
                TempData["error"] = "Промените не бяха записани!";
            return RedirectToAction("Index");
        }

        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            ApplicationUser user = (await _userManager.GetUserAsync(User))!;
            IdentityResult result = await _userManager.ChangePasswordAsync(user, viewModel.CurrentPassword, viewModel.NewPassword);
            if (!result.Succeeded)
            {
                foreach (IdentityError error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(viewModel);
            }

            // Обновява бисквитката, за да не бъде изхвърлен потребителят след смяната.
            await _signInManager.RefreshSignInAsync(user);
            TempData["success"] = "Паролата е сменена успешно!";
            return RedirectToAction("Index");
        }
    }
}
