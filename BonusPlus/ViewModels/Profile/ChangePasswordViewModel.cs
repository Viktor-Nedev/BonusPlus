using BonusPlus.Common.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BonusPlus.ViewModels.Profile
{
    public class ChangePasswordViewModel
    {
        [DisplayName("Текуща парола")]
        [Required(ErrorMessage = ValidationRules.Required)]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = string.Empty;

        [DisplayName("Нова парола")]
        [Required(ErrorMessage = ValidationRules.Required)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = ValidationRules.Length)]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [DisplayName("Повторете новата парола")]
        [Required(ErrorMessage = ValidationRules.Required)]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "Двете пароли не съвпадат.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
