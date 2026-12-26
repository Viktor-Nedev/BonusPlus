using BonusPlus.Common.Constants;
using BonusPlus.Common.Enums;
using BonusPlus.Common.Extensions;
using BonusPlus.Common.Utils;
using BonusPlus.Data;
using BonusPlus.Data.Entities;
using BonusPlus.Services;
using BonusPlus.ViewModels.AnnualBonus;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BonusPlus.Controllers
{
    // Всички роли разглеждат бонуси, но само администраторът ги създава и променя.
    [Authorize]
    public class AnnualBonusController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly BonusService _bonusService;
        private readonly UserManager<ApplicationUser> _userManager;

        public AnnualBonusController(ApplicationDbContext context, BonusService bonusService,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _bonusService = bonusService;
            _userManager = userManager;
        }

        public IActionResult Index(AnnualBonusTableViewModel model)
        {
            IQueryable<AnnualBonus> query = Search(model, GetVisibleBonuses());

            model.LoadPage(query
                .Include(b => b.Employee)
                .OrderByDescending(b => b.Year)
                .ThenBy(b => b.Employee.FirstName)
                .ThenBy(b => b.Employee.LastName));

            if (!User.IsInRole(RoleNames.Employee))
                model.Employees = DropdownHelper.GetEmployeeList(_context, GetManagerDepartment());
            return View(model);
        }

        public IActionResult Details(int id)
        {
            AnnualBonus? bonus = GetVisibleBonuses()
                .Include(b => b.Employee)
                .FirstOrDefault(b => b.Id == id);
            if (bonus == null)
                return BonusNotFound();

            var viewModel = new AnnualBonusDetailsViewModel
            {
                Bonus = bonus,
                WorkEvents = _context.WorkEvents
                    .Include(e => e.EventType)
                    .Include(e => e.CreatedBy)
                    .Where(e => e.EmployeeId == bonus.EmployeeId && e.Date.Year == bonus.Year)
                    .OrderBy(e => e.Date)
                    .ToList(),
            };
            if (User.IsInRole(RoleNames.Administrator))
                viewModel.NextStatuses = BonusService.GetNextStatuses(bonus.Status);
            return View(viewModel);
        }

        [Authorize(Roles = RoleNames.Administrator)]
        public IActionResult Create()
        {
            var viewModel = new AnnualBonusViewModel();
            viewModel.Employees = DropdownHelper.GetEmployeeList(_context);
            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = RoleNames.Administrator)]
        public IActionResult Create(AnnualBonusViewModel viewModel)
        {
            viewModel.Employees = DropdownHelper.GetEmployeeList(_context);
            ValidateChoices(viewModel);
            if (!ModelState.IsValid)
                return View(viewModel);

            var entity = new AnnualBonus();
            try
            {
                Save(entity, viewModel);
            }
            catch (DbUpdateException)
            {
                TempData["error"] = "Бонусът не може да бъде добавен!";
                return View(viewModel);
            }

            TempData["success"] = $"Бонусът за {entity.Year} г. е изчислен: {entity.BonusAmount.ToLeva()}";
            return RedirectToAction("Details", new { id = entity.Id });
        }

        [Authorize(Roles = RoleNames.Administrator)]
        public IActionResult Update(int id)
        {
            AnnualBonus? entity = FindUnlocked(id);
            if (entity == null)
                return RedirectToAction("Index");

            var viewModel = new AnnualBonusViewModel();
            viewModel.MapFrom(entity);
            viewModel.Employees = DropdownHelper.GetEmployeeList(_context, null, entity.EmployeeId);
            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = RoleNames.Administrator)]
        public IActionResult Update(AnnualBonusViewModel viewModel)
        {
            AnnualBonus? entity = FindUnlocked(viewModel.Id ?? 0);
            if (entity == null)
                return RedirectToAction("Index");

            viewModel.Employees = DropdownHelper.GetEmployeeList(_context, null, entity.EmployeeId);
            ValidateChoices(viewModel);
            if (!ModelState.IsValid)
                return View(viewModel);

            try
            {
                Save(entity, viewModel);
            }
            catch (DbUpdateException)
            {
                TempData["error"] = "Промените не бяха записани!";
                return View(viewModel);
            }

            TempData["success"] = $"Бонусът е преизчислен: {entity.BonusAmount.ToLeva()}";
            return RedirectToAction("Details", new { id = entity.Id });
        }

        [HttpPost]
        [Authorize(Roles = RoleNames.Administrator)]
        public IActionResult Delete(int id)
        {
            AnnualBonus? entity = FindUnlocked(id);
            if (entity == null)
                return RedirectToAction("Index");

            try
            {
                _context.AnnualBonuses.Remove(entity);
                _context.SaveChanges();
                TempData["success"] = "Бонусът е изтрит успешно!";
            }
            catch (DbUpdateException)
            {
                TempData["error"] = "Възникна грешка при изтриването!";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize(Roles = RoleNames.Administrator)]
        public IActionResult ChangeStatus(int id, BonusStatus status)
        {
            AnnualBonus? entity = _context.AnnualBonuses.Find(id);
            if (entity == null)
                return BonusNotFound();

            if (BonusService.GetNextStatuses(entity.Status).Contains(status))
            {
                entity.Status = status;
                _context.SaveChanges();
                TempData["success"] = $"Новият статус на бонуса е „{status.GetDisplayName()}“.";
            }
            else
            {
                TempData["error"] = $"Бонус със статус „{entity.Status.GetDisplayName()}“ не може да получи този статус!";
            }
            return RedirectToAction("Details", new { id });
        }

        // Администраторът вижда всичко, мениджърът – своя отдел, служителят – само своите бонуси.
        private IQueryable<AnnualBonus> GetVisibleBonuses()
        {
            IQueryable<AnnualBonus> query = _context.AnnualBonuses;

            if (User.IsInRole(RoleNames.Administrator))
                return query;

            if (User.IsInRole(RoleNames.Manager))
            {
                Department? department = GetManagerDepartment();
                return query.Where(b => b.Employee.Department == department);
            }

            string userId = _userManager.GetUserId(User)!;
            return query.Where(b => b.EmployeeId == userId);
        }

        private Department? GetManagerDepartment()
        {
            if (!User.IsInRole(RoleNames.Manager))
                return null;

            return _context.Users.Find(_userManager.GetUserId(User))!.Department;
        }

        // Одобрен или изплатен бонус не може да се редактира и изтрива.
        private AnnualBonus? FindUnlocked(int id)
        {
            AnnualBonus? entity = _context.AnnualBonuses.Find(id);

            if (entity == null)
                TempData["error"] = "Бонусът не може да бъде намерен!";
            else if (entity.IsLocked)
                TempData["error"] = $"Бонус със статус „{entity.Status.GetDisplayName()}“ не може да се редактира или изтрива!";
            else
                return entity;

            return null;
        }

        private void ValidateChoices(AnnualBonusViewModel viewModel)
        {
            var employee = viewModel.Employees.FirstOrDefault(e => e.Value == viewModel.EmployeeId);
            if (!string.IsNullOrEmpty(viewModel.EmployeeId) && employee == null)
                ModelState.AddModelError(nameof(viewModel.EmployeeId), "Изберете служител от списъка.");

            if (viewModel.Year != null && !DropdownHelper.GetYearList().Any(y => y.Value == viewModel.Year.ToString()))
                ModelState.AddModelError(nameof(viewModel.Year), "Изберете година от списъка.");

            // За един служител и една година не може да има втори бонус.
            bool exists = _context.AnnualBonuses.Any(b => b.EmployeeId == viewModel.EmployeeId
                && b.Year == viewModel.Year && b.Id != viewModel.Id);
            if (exists)
                ModelState.AddModelError(string.Empty, $"{employee?.Text} вече има бонус за {viewModel.Year} г.");
        }

        private void Save(AnnualBonus entity, AnnualBonusViewModel viewModel)
        {
            viewModel.MapTo(entity);
            _bonusService.Calculate(entity);
            entity.Status = BonusStatus.Calculated;

            if (entity.Id == 0)
                _context.AnnualBonuses.Add(entity);
            _context.SaveChanges();
        }

        private IQueryable<AnnualBonus> Search(AnnualBonusTableViewModel model, IQueryable<AnnualBonus> query)
        {
            if (!string.IsNullOrEmpty(model.EmployeeId))
                query = query.Where(b => b.EmployeeId == model.EmployeeId);
            if (model.Year.HasValue)
                query = query.Where(b => b.Year == model.Year.Value);
            if (model.Status.HasValue)
                query = query.Where(b => b.Status == model.Status.Value);
            return query;
        }

        private IActionResult BonusNotFound()
        {
            TempData["error"] = "Бонусът не може да бъде намерен!";
            return RedirectToAction("Index");
        }
    }
}
