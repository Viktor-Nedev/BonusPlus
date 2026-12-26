using BonusPlus.Common.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Entities = BonusPlus.Data.Entities;

namespace BonusPlus.ViewModels.AnnualBonus
{
    public class AnnualBonusViewModel
    {
        public int? Id { get; set; }

        [DisplayName("Служител")]
        [Required(ErrorMessage = ValidationRules.Required)]
        public string EmployeeId { get; set; } = string.Empty;

        [DisplayName("Година")]
        [Required(ErrorMessage = ValidationRules.Required)]
        public int? Year { get; set; } = DateTime.Today.Year;

        // Целта не може да е 0, защото на нея се дели.
        [DisplayName("Годишна цел")]
        [Required(ErrorMessage = ValidationRules.Required)]
        [Range(1, 1000000000, ErrorMessage = "Годишната цел трябва да е поне 1 и най-много 1 милиард.")]
        public decimal? Target { get; set; }

        [DisplayName("Постигнат резултат")]
        [Required(ErrorMessage = ValidationRules.Required)]
        [Range(0, 1000000000, ErrorMessage = "Постигнатият резултат не може да е отрицателен или над 1 милиард.")]
        public decimal? Result { get; set; }

        [DisplayName("Базова сума (лв.)")]
        [Required(ErrorMessage = ValidationRules.Required)]
        [Range(0, 1000000, ErrorMessage = "Базовата сума не може да е отрицателна или над 1 милион.")]
        public decimal? BaseAmount { get; set; }

        [ValidateNever]
        public List<SelectListItem> Employees { get; set; } = new List<SelectListItem>();

        public void MapTo(Entities.AnnualBonus entity)
        {
            entity.EmployeeId = EmployeeId;
            entity.Year = Year!.Value;
            entity.Target = Target!.Value;
            entity.Result = Result!.Value;
            entity.BaseAmount = BaseAmount!.Value;
        }

        public void MapFrom(Entities.AnnualBonus entity)
        {
            Id = entity.Id;
            EmployeeId = entity.EmployeeId;
            Year = entity.Year;
            Target = entity.Target;
            Result = entity.Result;
            BaseAmount = entity.BaseAmount;
        }
    }
}
