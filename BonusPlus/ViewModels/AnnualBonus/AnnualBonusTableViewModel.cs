using BonusPlus.Common.BaseModels;
using BonusPlus.Common.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using Entities = BonusPlus.Data.Entities;

namespace BonusPlus.ViewModels.AnnualBonus
{
    public class AnnualBonusTableViewModel : BaseTableViewModel<Entities.AnnualBonus>
    {
        [DisplayName("Служител")]
        public string? EmployeeId { get; set; }

        [DisplayName("Година")]
        public int? Year { get; set; }

        [DisplayName("Статус")]
        public BonusStatus? Status { get; set; }

        public List<SelectListItem> Employees { get; set; } = new List<SelectListItem>();
    }
}
