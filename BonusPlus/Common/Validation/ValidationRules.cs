namespace BonusPlus.Common.Validation
{
    // Общите шаблони и съобщения за проверка на формите. {0} е името на полето.
    public static class ValidationRules
    {
        public const string Required = "Полето „{0}“ е задължително.";
        public const string Length = "Полето „{0}“ трябва да е между {2} и {1} символа.";
        public const string MaxLength = "Полето „{0}“ може да е най-много {1} символа.";
        public const string Range = "Полето „{0}“ трябва да е между {1} и {2}.";

        // Само букви, интервал и тире, като първият знак е буква.
        public const string NamePattern = @"^[A-Za-zА-Яа-я][A-Za-zА-Яа-я \-]*$";
        public const string NameMessage = "Полето „{0}“ може да съдържа само букви, интервал и тире.";

        // Текст, точка след @ и поне две букви накрая.
        public const string EmailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$";
        public const string EmailMessage = "Въведете валиден имейл, например ime@firma.bg.";

        // Български номер: 0888123456 или +359888123456.
        public const string PhonePattern = @"^(\+359|0)[1-9]\d{7,8}$";
        public const string PhoneMessage = "Въведете валиден телефон, например 0888123456 или +359888123456.";
    }
}
