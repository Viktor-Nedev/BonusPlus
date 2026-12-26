using BonusPlus.Common.BaseModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using Entities = BonusPlus.Data.Entities;

namespace BonusPlus.ViewModels.WorkEvent
{
    public class WorkEventTableViewModel : BaseTableViewModel<Entities.WorkEvent>
    {
        [DisplayName("Служител")]
        public string? EmployeeId { get; set; }

        [DisplayName("Вид събитие")]
        public int? EventTypeId { get; set; }

        // „date“ е възходящо, „-date“ е низходящо.
        public string SortOrder { get; set; } = "-date";

        public List<SelectListItem> Employees { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> EventTypes { get; set; } = new List<SelectListItem>();

        // Номерата на събитията от страницата, които потребителят може да променя.
        public HashSet<int> EditableIds { get; set; } = new HashSet<int>();

        // Номерата на събитията, заключени от одобрен или изплатен бонус.
        public HashSet<int> LockedIds { get; set; } = new HashSet<int>();
    }
}
