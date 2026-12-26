using BonusPlus.Common.Enums;
using BonusPlus.Common.Validation;
using BonusPlus.Data.Entities;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BonusPlus.ViewModels.User
{
    // Формата, с която администраторът добавя и редактира потребители.
    public class UserViewModel : PersonViewModel
    {
        public string? Id { get; set; }

        [DisplayName("Имейл")]
        [Required(ErrorMessage = ValidationRules.Required)]
        [StringLength(100, ErrorMessage = ValidationRules.MaxLength)]
        [RegularExpression(ValidationRules.EmailPattern, ErrorMessage = ValidationRules.EmailMessage)]
        public string Email { get; set; } = string.Empty;

        // При редактиране може да остане празна и тогава паролата не се променя.
        [DisplayName("Парола")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = ValidationRules.Length)]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [DisplayName("Роля")]
        [Required(ErrorMessage = ValidationRules.Required)]
        public string Role { get; set; } = string.Empty;

        [DisplayName("Отдел")]
        [Required(ErrorMessage = ValidationRules.Required)]
        [EnumDataType(typeof(Department), ErrorMessage = "Изберете отдел от списъка.")]
        public Department? Department { get; set; }

        [DisplayName("Активен профил")]
        public bool IsActive { get; set; } = true;

        public void MapTo(ApplicationUser entity)
        {
            entity.UserName = Email;
            entity.Email = Email;
            entity.FirstName = FirstName.Trim();
            entity.LastName = LastName.Trim();
            entity.PhoneNumber = PhoneNumber;
            entity.Department = Department!.Value;
            entity.IsActive = IsActive;
        }

        public void MapFrom(ApplicationUser entity)
        {
            Id = entity.Id;
            Email = entity.Email ?? string.Empty;
            FirstName = entity.FirstName;
            LastName = entity.LastName;
            PhoneNumber = entity.PhoneNumber ?? string.Empty;
            Department = entity.Department;
            IsActive = entity.IsActive;
        }
    }
}
