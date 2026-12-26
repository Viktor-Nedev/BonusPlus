using BonusPlus.Common.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Entities = BonusPlus.Data.Entities;

namespace BonusPlus.ViewModels.WorkEvent
{
    public class WorkEventViewModel
    {
        public int? Id { get; set; }

        [DisplayName("Служител")]
        [Required(ErrorMessage = ValidationRules.Required)]
        public string EmployeeId { get; set; } = string.Empty;

        [DisplayName("Вид събитие")]
        [Required(ErrorMessage = ValidationRules.Required)]
        public int? EventTypeId { get; set; }

        [DisplayName("Дата")]
        [Required(ErrorMessage = ValidationRules.Required)]
        [DataType(DataType.Date)]
        [NotInFuture]
        public DateTime? Date { get; set; } = DateTime.Today;

        [DisplayName("Количество")]
        [Required(ErrorMessage = ValidationRules.Required)]
        [Range(1, 1000, ErrorMessage = ValidationRules.Range)]
        public int? Quantity { get; set; } = 1;

        [DisplayName("Коментар (по желание)")]
        [StringLength(500, ErrorMessage = ValidationRules.MaxLength)]
        public string? Comment { get; set; }

        [ValidateNever]
        public List<SelectListItem> Employees { get; set; } = new List<SelectListItem>();

        [ValidateNever]
        public List<SelectListItem> EventTypes { get; set; } = new List<SelectListItem>();

        public void MapTo(Entities.WorkEvent entity)
        {
            entity.EmployeeId = EmployeeId;
            entity.EventTypeId = EventTypeId!.Value;
            entity.Date = Date!.Value.Date;
            entity.Quantity = Quantity!.Value;
            entity.Comment = Comment?.Trim();
        }

        public void MapFrom(Entities.WorkEvent entity)
        {
            Id = entity.Id;
            EmployeeId = entity.EmployeeId;
            EventTypeId = entity.EventTypeId;
            Date = entity.Date;
            Quantity = entity.Quantity;
            Comment = entity.Comment;
        }
    }
}
