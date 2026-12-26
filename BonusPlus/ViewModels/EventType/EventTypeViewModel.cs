using BonusPlus.Common.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Entities = BonusPlus.Data.Entities;

namespace BonusPlus.ViewModels.EventType
{
    public class EventTypeViewModel
    {
        public int? Id { get; set; }

        [DisplayName("Наименование")]
        [Required(ErrorMessage = ValidationRules.Required)]
        [StringLength(100, MinimumLength = 3, ErrorMessage = ValidationRules.Length)]
        public string Name { get; set; } = string.Empty;

        // Шаблонът не допуска 0: точките са положителни или отрицателни.
        [DisplayName("Точки")]
        [Required(ErrorMessage = ValidationRules.Required)]
        [Range(-100, 100, ErrorMessage = ValidationRules.Range)]
        [RegularExpression(@"^-?[1-9]\d*$", ErrorMessage = "Точките трябва да са цяло число, различно от 0.")]
        public int? Points { get; set; }

        [DisplayName("Активен вид")]
        public bool IsActive { get; set; } = true;

        public void MapTo(Entities.EventType entity)
        {
            entity.Name = Name.Trim();
            entity.Points = Points!.Value;
            entity.IsActive = IsActive;
        }

        public void MapFrom(Entities.EventType entity)
        {
            Id = entity.Id;
            Name = entity.Name;
            Points = entity.Points;
            IsActive = entity.IsActive;
        }
    }
}
