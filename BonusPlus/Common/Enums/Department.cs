using System.ComponentModel.DataAnnotations;

namespace BonusPlus.Common.Enums
{
    public enum Department
    {
        [Display(Name = "Продажби")]
        Sales = 1,

        [Display(Name = "Поддръжка")]
        Support = 2,

        [Display(Name = "Склад")]
        Warehouse = 3,

        [Display(Name = "Администрация")]
        Administration = 4,
    }
}
