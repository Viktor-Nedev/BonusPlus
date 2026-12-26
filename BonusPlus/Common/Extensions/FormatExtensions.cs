using BonusPlus.Services;

namespace BonusPlus.Common.Extensions
{
    // Как се показват сумите и процентите в целия сайт.
    public static class FormatExtensions
    {
        public static string ToLeva(this decimal amount) => $"{amount:N2} лв.";

        // Равностойността в евро по фиксирания курс.
        public static string ToEuroText(this decimal leva) => $"≈ {BonusCalculator.ToEuro(leva):N2} €";

        // 90,00 -> 90%, 87,50 -> 87,5%
        public static string ToPercent(this decimal percent) => $"{percent:0.##}%";

        // 200000,00 -> 200 000
        public static string ToNumber(this decimal number) => number.ToString("#,0.##");
    }
}
