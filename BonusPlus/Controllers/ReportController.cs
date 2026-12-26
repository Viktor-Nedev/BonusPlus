using BonusPlus.Common.Constants;
using BonusPlus.Common.Enums;
using BonusPlus.Data;
using BonusPlus.Data.Entities;
using BonusPlus.ViewModels.Report;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BonusPlus.Controllers
{
    [Authorize(Roles = RoleNames.Administrator)]
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? year)
        {
            var viewModel = new ReportViewModel { Year = year ?? GetLastYearWithBonuses() };

            // Отхвърлените бонуси не се изплащат, затова не влизат в справките.
            List<AnnualBonus> bonuses = _context.AnnualBonuses
                .Include(b => b.Employee)
                .Where(b => b.Year == viewModel.Year && b.Status != BonusStatus.Rejected)
                .OrderByDescending(b => b.BonusAmount)
                .ThenBy(b => b.Employee.FirstName)
                .ThenBy(b => b.Employee.LastName)
                .ToList();

            viewModel.Departments = GetDepartmentTotals(bonuses);
            viewModel.Ranking = GetRanking(bonuses);
            return View(viewModel);
        }

        // Показват се всички отдели, дори тези без бонуси за годината.
        private static List<DepartmentTotalViewModel> GetDepartmentTotals(List<AnnualBonus> bonuses)
        {
            var totals = new List<DepartmentTotalViewModel>();
            foreach (Department department in Enum.GetValues<Department>())
            {
                List<AnnualBonus> inDepartment = bonuses.Where(b => b.Employee.Department == department).ToList();
                totals.Add(new DepartmentTotalViewModel
                {
                    Department = department,
                    BonusesCount = inDepartment.Count,
                    Total = inDepartment.Sum(b => b.BonusAmount),
                });
            }
            return totals;
        }

        // Служителите с еднакъв бонус са на едно и също място.
        private static List<RankingRowViewModel> GetRanking(List<AnnualBonus> bonuses)
        {
            return bonuses
                .Select(bonus => new RankingRowViewModel
                {
                    Position = bonuses.Count(b => b.BonusAmount > bonus.BonusAmount) + 1,
                    Bonus = bonus,
                })
                .ToList();
        }

        private int GetLastYearWithBonuses()
        {
            return _context.AnnualBonuses.Max(b => (int?)b.Year) ?? DateTime.Today.Year;
        }
    }
}
