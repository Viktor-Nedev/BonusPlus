using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace BonusPlus.Common.Extensions
{
    public static class EnumExtensions
    {
        // Връща текста от атрибута [Display(Name = "...")] на стойността.
        public static string GetDisplayName(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttribute<DisplayAttribute>();
            return attribute?.GetName() ?? value.ToString();
        }
    }
}
