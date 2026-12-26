using BonusPlus.Common.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BonusPlus.Common.Utils
{
    public static class EnumHelper
    {
        // Прави списък за падащо меню от всеки enum, например GetList<Department>().
        public static List<SelectListItem> GetList<T>() where T : struct, Enum
        {
            return Enum.GetValues<T>()
                .Select(e => new SelectListItem
                {
                    Value = Convert.ToInt32(e).ToString(),
                    Text = e.GetDisplayName()
                })
                .ToList();
        }
    }
}
