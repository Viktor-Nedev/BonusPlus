using BonusPlus.Common.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BonusPlus.ViewModels.User
{
    // Общите полета за регистрация, управление на потребители и личен профил.
    public class PersonViewModel
    {
        [DisplayName("Име")]
        [Required(ErrorMessage = ValidationRules.Required)]
        [StringLength(50, MinimumLength = 2, ErrorMessage = ValidationRules.Length)]
        [RegularExpression(ValidationRules.NamePattern, ErrorMessage = ValidationRules.NameMessage)]
        public string FirstName { get; set; } = string.Empty;

        [DisplayName("Фамилия")]
        [Required(ErrorMessage = ValidationRules.Required)]
        [StringLength(50, MinimumLength = 2, ErrorMessage = ValidationRules.Length)]
        [RegularExpression(ValidationRules.NamePattern, ErrorMessage = ValidationRules.NameMessage)]
        public string LastName { get; set; } = string.Empty;

        [DisplayName("Телефон")]
        [Required(ErrorMessage = ValidationRules.Required)]
        [RegularExpression(ValidationRules.PhonePattern, ErrorMessage = ValidationRules.PhoneMessage)]
        public string PhoneNumber { get; set; } = string.Empty;
    }
}
