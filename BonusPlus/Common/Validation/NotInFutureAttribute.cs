using System.ComponentModel.DataAnnotations;

namespace BonusPlus.Common.Validation
{
    // Не допуска дата в бъдещето или твърде стара дата.
    public class NotInFutureAttribute : ValidationAttribute
    {
        public const int MinYear = 2000;

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime date)
            {
                if (date.Date > DateTime.Today)
                    return new ValidationResult("Датата не може да е в бъдещето.");
                if (date.Year < MinYear)
                    return new ValidationResult($"Датата не може да е преди {MinYear} г.");
            }
            return ValidationResult.Success;
        }
    }
}
