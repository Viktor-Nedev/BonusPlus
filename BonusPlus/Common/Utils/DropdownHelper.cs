using BonusPlus.Common.Constants;
using BonusPlus.Common.Enums;
using BonusPlus.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BonusPlus.Common.Utils
{
    // Списъците за падащите менюта.
    public static class DropdownHelper
    {
        public static List<SelectListItem> GetRoleList()
        {
            return RoleNames.All
                .Select(role => new SelectListItem { Value = role, Text = role })
                .ToList();
        }

        public static List<SelectListItem> GetActiveStateList()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "true", Text = "Активни" },
                new SelectListItem { Value = "false", Text = "Неактивни" },
            };
        }

        // Само активните потребители с роля „служител“. Мениджърът подава своя отдел.
        // includeId добавя служителя от вече записано събитие или бонус, дори да е станал неактивен.
        public static List<SelectListItem> GetEmployeeList(ApplicationDbContext context,
            Department? department = null, string? includeId = null)
        {
            var employees =
                from user in context.Users
                join userRole in context.UserRoles on user.Id equals userRole.UserId
                join role in context.Roles on userRole.RoleId equals role.Id
                where (role.Name == RoleNames.Employee && user.IsActive) || user.Id == includeId
                select user;

            if (department.HasValue)
                employees = employees.Where(u => u.Department == department.Value);

            return employees
                .OrderBy(u => u.FirstName).ThenBy(u => u.LastName)
                .Select(u => new SelectListItem { Value = u.Id, Text = u.FirstName + " " + u.LastName })
                .ToList();
        }

        // Само активните видове събития, с точките им в скоби.
        public static List<SelectListItem> GetEventTypeList(ApplicationDbContext context, int? includeId = null)
        {
            return context.EventTypes
                .Where(t => t.IsActive || t.Id == includeId)
                .OrderBy(t => t.Name)
                .Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Name + " (" + (t.Points > 0 ? "+" : "") + t.Points + ")"
                })
                .ToList();
        }

        // Текущата година и предишните десет.
        public static List<SelectListItem> GetYearList()
        {
            return Enumerable.Range(0, 11)
                .Select(i => (DateTime.Today.Year - i).ToString())
                .Select(year => new SelectListItem { Value = year, Text = year })
                .ToList();
        }
    }
}
