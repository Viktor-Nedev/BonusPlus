namespace BonusPlus.Services
{
    // Правилата за изчисляване на бонуса от заданието. Класът не ползва базата данни,
    // затова формулата се проверява лесно с unit тестове.
    public static class BonusCalculator
    {
        public const decimal PointValue = 10m;          // лева за една точка
        public const decimal MinCompletion = 70m;       // под този процент няма бонус
        public const decimal MaxCompletion = 120m;      // над този процент изпълнението не расте
        public const decimal LevaPerEuro = 1.95583m;    // фиксираният курс на еврото

        // Изпълнение = постигнат резултат / годишна цел × 100
        public static decimal CalculateCompletion(decimal target, decimal result)
        {
            if (target <= 0)
                throw new ArgumentOutOfRangeException(nameof(target), "Годишната цел трябва да е по-голяма от 0.");

            return result * 100 / target;
        }

        // Бонус = базова сума × изпълнение / 100 + точки за поведение × 10 лв.
        public static decimal CalculateBonus(decimal target, decimal result, decimal baseAmount, int behaviorPoints)
        {
            decimal completion = CalculateCompletion(target, result);

            if (completion < MinCompletion)
                return 0;

            decimal countedCompletion = Math.Min(completion, MaxCompletion);
            decimal bonus = baseAmount * countedCompletion / 100 + behaviorPoints * PointValue;

            return Math.Max(0, Math.Round(bonus, 2, MidpointRounding.AwayFromZero));
        }

        public static decimal ToEuro(decimal leva)
        {
            return Math.Round(leva / LevaPerEuro, 2, MidpointRounding.AwayFromZero);
        }
    }
}
