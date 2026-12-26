using System.ComponentModel.DataAnnotations;

namespace BonusPlus.Common.Enums
{
    public enum BonusStatus
    {
        [Display(Name = "Изчислен")]
        Calculated = 1,

        [Display(Name = "Одобрен")]
        Approved = 2,

        [Display(Name = "Изплатен")]
        Paid = 3,

        [Display(Name = "Отхвърлен")]
        Rejected = 4,
    }
}
