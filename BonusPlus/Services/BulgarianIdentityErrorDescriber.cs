using Microsoft.AspNetCore.Identity;

namespace BonusPlus.Services
{
    // Превежда съобщенията на Identity, които потребителят може да види.
    public class BulgarianIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError DuplicateUserName(string userName) =>
            new() { Code = nameof(DuplicateUserName), Description = $"Вече има потребител с имейл „{userName}“." };

        public override IdentityError DuplicateEmail(string email) =>
            new() { Code = nameof(DuplicateEmail), Description = $"Вече има потребител с имейл „{email}“." };

        public override IdentityError InvalidUserName(string? userName) =>
            new() { Code = nameof(InvalidUserName), Description = "Имейлът може да съдържа само латински букви, цифри и знаците . _ - +" };

        public override IdentityError InvalidEmail(string? email) =>
            new() { Code = nameof(InvalidEmail), Description = "Имейлът не е валиден." };

        public override IdentityError PasswordTooShort(int length) =>
            new() { Code = nameof(PasswordTooShort), Description = $"Паролата трябва да е поне {length} символа." };

        public override IdentityError PasswordRequiresDigit() =>
            new() { Code = nameof(PasswordRequiresDigit), Description = "Паролата трябва да съдържа поне една цифра." };

        public override IdentityError PasswordRequiresUpper() =>
            new() { Code = nameof(PasswordRequiresUpper), Description = "Паролата трябва да съдържа поне една главна латинска буква." };

        public override IdentityError PasswordMismatch() =>
            new() { Code = nameof(PasswordMismatch), Description = "Текущата парола не е вярна." };

        public override IdentityError DefaultError() =>
            new() { Code = nameof(DefaultError), Description = "Възникна неочаквана грешка." };
    }
}
