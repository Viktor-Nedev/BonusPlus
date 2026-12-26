using BonusPlus.Common.Constants;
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
    }
}
