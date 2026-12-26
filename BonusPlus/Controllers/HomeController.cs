using BonusPlus.Common.Constants;
using BonusPlus.Common.Enums;
using BonusPlus.Common.Extensions;
using BonusPlus.Data;
using BonusPlus.Data.Entities;
using BonusPlus.Services;
using BonusPlus.ViewModels;
using BonusPlus.ViewModels.Home;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace BonusPlus.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Гостът вижда представянето на системата, а влезлият потребител – своето табло.
        public async Task<IActionResult> Index()
        {
            ApplicationUser? user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                List<EventType> eventTypes = _context.EventTypes
                    .Where(t => t.IsActive)
                    .OrderByDescending(t => t.Points)
                    .Take(6)
                    .ToList();
                return View(eventTypes);
            }

            if (User.IsInRole(RoleNames.Administrator))
                return View("Dashboard", GetAdministratorDashboard(user));
            if (User.IsInRole(RoleNames.Manager))
                return View("Dashboard", GetManagerDashboard(user));
            return View("Dashboard", GetEmployeeDashboard(user));
        }

        // Калкулаторът на началната страница взима сумата оттук,
        // за да не се повтаря формулата и в JavaScript.
        public IActionResult Calculate(
            [Range(1, 1000000000)] decimal target,
            [Range(0, 1000000000)] decimal result,
            [Range(0, 1000000)] decimal baseAmount,
            [Range(-1000, 1000)] int points)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            decimal completion = BonusCalculator.CalculateCompletion(target, result);
            decimal bonus = BonusCalculator.CalculateBonus(target, result, baseAmount, points);

            string message = "Базовата сума според изпълнението плюс по 10 лв. за всяка точка.";
            if (completion < BonusCalculator.MinCompletion)
                message = "Под 70% от целта няма бонус, независимо от точките.";
            else if (completion > BonusCalculator.MaxCompletion)
                message = "Над 120% изпълнението не расте: брои се за 120%.";
            else if (bonus == 0)
                message = "Отрицателните точки са повече от сумата, затова бонусът е 0.";

            return Json(new
            {
                level = Math.Clamp(completion / BonusCalculator.MaxCompletion, 0, 1),
                percent = Math.Round(completion, 2, MidpointRounding.ToZero).ToPercent(),
                bonus = bonus.ToLeva(),
                euro = bonus.ToEuroText(),
                message,
            });
        }

        public IActionResult Help()
        {
            return View();
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        // Страниците за грешки се показват и след POST заявка, затова тук токенът не се проверява.
        [IgnoreAntiforgeryToken]
        public IActionResult Status(int id)
        {
            return View(id);
        }

        [IgnoreAntiforgeryToken]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private DashboardViewModel GetAdministratorDashboard(ApplicationUser user)
        {
            int inactiveUsers = _context.Users.Count(u => !u.IsActive);
            int calculated = _context.AnnualBonuses.Count(b => b.Status == BonusStatus.Calculated);
            int approved = _context.AnnualBonuses.Count(b => b.Status == BonusStatus.Approved);
            int events = _context.WorkEvents.Count(e => e.Date.Year == DateTime.Today.Year);

            var viewModel = new DashboardViewModel { FirstName = user.FirstName };
            AddCell(viewModel, inactiveUsers.ToString(), "Неактивни профили", Url.Action("Index", "User", new { IsActive = false }), inactiveUsers > 0);
            AddCell(viewModel, calculated.ToString(), "Бонуси за одобрение", Url.Action("Index", "AnnualBonus", new { Status = (int)BonusStatus.Calculated }), calculated > 0);
            AddCell(viewModel, approved.ToString(), "Бонуси за изплащане", Url.Action("Index", "AnnualBonus", new { Status = (int)BonusStatus.Approved }), approved > 0);
            AddCell(viewModel, events.ToString(), "Събития тази година", Url.Action("Index", "WorkEvent"));
            viewModel.LatestEvents = GetLatestEvents(_context.WorkEvents);
            return viewModel;
        }

        private DashboardViewModel GetManagerDashboard(ApplicationUser user)
        {
            IQueryable<WorkEvent> events = _context.WorkEvents.Where(e => e.Employee.Department == user.Department);
            IQueryable<WorkEvent> thisYear = events.Where(e => e.Date.Year == DateTime.Today.Year);
            int bonuses = _context.AnnualBonuses.Count(b => b.Employee.Department == user.Department);

            var viewModel = new DashboardViewModel { FirstName = user.FirstName };
            AddCell(viewModel, thisYear.Count().ToString(), "Събития в отдела тази година", Url.Action("Index", "WorkEvent"));
            AddCell(viewModel, thisYear.Count(e => e.CreatedById == user.Id).ToString(), "Въведени от вас тази година", Url.Action("Index", "WorkEvent"));
            AddCell(viewModel, thisYear.Sum(e => e.TotalPoints).ToString(), "Точки на отдела тази година", Url.Action("Index", "WorkEvent", new { SortOrder = "-points" }));
            AddCell(viewModel, bonuses.ToString(), "Годишни бонуси в отдела", Url.Action("Index", "AnnualBonus"));
            viewModel.LatestEvents = GetLatestEvents(events);
            return viewModel;
        }

        private DashboardViewModel GetEmployeeDashboard(ApplicationUser user)
        {
            IQueryable<WorkEvent> events = _context.WorkEvents.Where(e => e.EmployeeId == user.Id);
            IQueryable<WorkEvent> thisYear = events.Where(e => e.Date.Year == DateTime.Today.Year);

            var viewModel = new DashboardViewModel { FirstName = user.FirstName };
            AddCell(viewModel, thisYear.Sum(e => e.TotalPoints).ToString(), "Точки тази година", Url.Action("Index", "WorkEvent"));
            AddCell(viewModel, thisYear.Count().ToString(), "Събития тази година", Url.Action("Index", "WorkEvent"));
            viewModel.LatestEvents = GetLatestEvents(events);
            viewModel.LatestBonus = _context.AnnualBonuses
                .Where(b => b.EmployeeId == user.Id)
                .OrderByDescending(b => b.Year)
                .FirstOrDefault();
            return viewModel;
        }

        private static void AddCell(DashboardViewModel viewModel, string value, string text, string? url, bool needsAttention = false)
        {
            viewModel.Cells.Add(new DashboardCellViewModel { Value = value, Text = text, Url = url ?? "/", NeedsAttention = needsAttention });
        }

        private static List<WorkEvent> GetLatestEvents(IQueryable<WorkEvent> events)
        {
            return events
                .Include(e => e.Employee)
                .Include(e => e.EventType)
                .OrderByDescending(e => e.Date)
                .ThenByDescending(e => e.Id)
                .Take(5)
                .ToList();
        }
    }
}
