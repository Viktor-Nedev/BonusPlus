using BonusPlus.Common.Constants;
using BonusPlus.Data;
using BonusPlus.Data.Entities;
using BonusPlus.ViewModels.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BonusPlus.Controllers
{
    [Authorize(Roles = RoleNames.Administrator)]
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public UserController(ApplicationDbContext context, UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public IActionResult Index(UserTableViewModel model)
        {
            // Ролята е в отделна таблица, затова свързваме трите таблици на Identity.
            IQueryable<UserRowViewModel> query =
                from user in _context.Users
                join userRole in _context.UserRoles on user.Id equals userRole.UserId
                join role in _context.Roles on userRole.RoleId equals role.Id
                select new UserRowViewModel
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email!,
                    PhoneNumber = user.PhoneNumber,
                    Role = role.Name!,
                    Department = user.Department,
                    IsActive = user.IsActive,
                };

            query = Search(model, query);
            model.LoadPage(query.OrderBy(u => u.IsActive).ThenBy(u => u.FirstName).ThenBy(u => u.LastName));
            return View(model);
        }

        public IActionResult Create()
        {
            return View(new UserViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(UserViewModel viewModel)
        {
            if (string.IsNullOrEmpty(viewModel.Password))
                ModelState.AddModelError(nameof(viewModel.Password), "Полето „Парола“ е задължително.");
            ValidateRole(viewModel);

            if (!ModelState.IsValid)
                return View(viewModel);

            var entity = new ApplicationUser();
            viewModel.MapTo(entity);

            IdentityResult result = await _userManager.CreateAsync(entity, viewModel.Password!);
            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(viewModel);
            }

            await _userManager.AddToRoleAsync(entity, viewModel.Role);
            TempData["success"] = $"Потребителят „{entity.FullName}“ е добавен успешно!";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(string id)
        {
            ApplicationUser? entity = await _userManager.FindByIdAsync(id ?? "");
            if (entity == null)
                return UserNotFound();

            var viewModel = new UserViewModel();
            viewModel.MapFrom(entity);
            viewModel.Role = (await _userManager.GetRolesAsync(entity)).FirstOrDefault() ?? "";
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UserViewModel viewModel)
        {
            ApplicationUser? entity = await _userManager.FindByIdAsync(viewModel.Id ?? "");
            if (entity == null)
                return UserNotFound();

            ValidateRole(viewModel);

            // Администраторът не може сам да си отнеме достъпа.
            bool isSelf = entity.Id == _userManager.GetUserId(User);
            if (isSelf && !viewModel.IsActive)
                ModelState.AddModelError(nameof(viewModel.IsActive), "Не можете да деактивирате собствения си профил.");
            if (isSelf && viewModel.Role != RoleNames.Administrator)
                ModelState.AddModelError(nameof(viewModel.Role), "Не можете да смените собствената си роля.");

            if (!ModelState.IsValid)
                return View(viewModel);

            // Или се записва всичко, или нищо.
            using var transaction = _context.Database.BeginTransaction();

            viewModel.MapTo(entity);
            IdentityResult result = await _userManager.UpdateAsync(entity);

            if (result.Succeeded && !string.IsNullOrEmpty(viewModel.Password))
            {
                string token = await _userManager.GeneratePasswordResetTokenAsync(entity);
                result = await _userManager.ResetPasswordAsync(entity, token, viewModel.Password);
            }

            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(viewModel);
            }

            if (!await _userManager.IsInRoleAsync(entity, viewModel.Role))
            {
                await _userManager.RemoveFromRolesAsync(entity, await _userManager.GetRolesAsync(entity));
                await _userManager.AddToRoleAsync(entity, viewModel.Role);
            }

            // Новият печат прави старите бисквитки невалидни и потребителят трябва да влезе отново.
            await _userManager.UpdateSecurityStampAsync(entity);
            transaction.Commit();

            if (isSelf)
                await _signInManager.RefreshSignInAsync(entity);

            TempData["success"] = $"Промените за „{entity.FullName}“ са записани успешно!";
            return RedirectToAction("Index");
        }

        // Бързо активиране на нов служител направо от списъка.
        [HttpPost]
        public async Task<IActionResult> Activate(string id)
        {
            ApplicationUser? entity = await _userManager.FindByIdAsync(id ?? "");
            if (entity == null)
                return UserNotFound();

            entity.IsActive = true;
            await _userManager.UpdateAsync(entity);
            TempData["success"] = $"Профилът на „{entity.FullName}“ е активиран!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            ApplicationUser? entity = await _userManager.FindByIdAsync(id ?? "");
            if (entity == null)
                return UserNotFound();

            bool hasHistory = _context.WorkEvents.Any(e => e.EmployeeId == entity.Id || e.CreatedById == entity.Id)
                || _context.AnnualBonuses.Any(b => b.EmployeeId == entity.Id);

            if (entity.Id == _userManager.GetUserId(User))
            {
                TempData["error"] = "Не можете да изтриете собствения си профил!";
            }
            else if (hasHistory)
            {
                TempData["error"] = $"„{entity.FullName}“ има записани събития или бонуси и не може да бъде изтрит. Направете профила неактивен.";
            }
            else
            {
                IdentityResult result = await _userManager.DeleteAsync(entity);
                if (result.Succeeded)
                    TempData["success"] = $"Потребителят „{entity.FullName}“ е изтрит успешно!";
                else
                    TempData["error"] = "Възникна грешка при изтриването!";
            }
            return RedirectToAction("Index");
        }

        private IQueryable<UserRowViewModel> Search(UserTableViewModel model, IQueryable<UserRowViewModel> query)
        {
            if (!string.IsNullOrWhiteSpace(model.Search))
            {
                string search = model.Search.Trim();
                query = query.Where(u => (u.FirstName + " " + u.LastName).Contains(search) || u.Email.Contains(search));
            }
            if (!string.IsNullOrEmpty(model.Role))
                query = query.Where(u => u.Role == model.Role);
            if (model.Department.HasValue)
                query = query.Where(u => u.Department == model.Department.Value);
            if (model.IsActive.HasValue)
                query = query.Where(u => u.IsActive == model.IsActive.Value);
            return query;
        }

        // Ролята идва от падащо меню, но заявката може да е подправена.
        private void ValidateRole(UserViewModel viewModel)
        {
            if (!string.IsNullOrEmpty(viewModel.Role) && !RoleNames.All.Contains(viewModel.Role))
                ModelState.AddModelError(nameof(viewModel.Role), "Изберете роля от списъка.");
        }

        private void AddErrors(IdentityResult result)
        {
            // Потребителското име е същото като имейла, затова грешката за него е излишна.
            foreach (IdentityError error in result.Errors.Where(e => e.Code != "DuplicateUserName"))
                ModelState.AddModelError(string.Empty, error.Description);
        }

        private IActionResult UserNotFound()
        {
            TempData["error"] = "Потребителят не може да бъде намерен!";
            return RedirectToAction("Index");
        }
    }
}
