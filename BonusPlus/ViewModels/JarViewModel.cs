using BonusPlus.Services;
using System.Globalization;

namespace BonusPlus.ViewModels
{
    // Данните за буркана с мед (частичния изглед _Jar).
    public class JarViewModel
    {
        // Различен за всеки буркан на страницата.
        public string Id { get; set; } = "jar";
        public decimal Percent { get; set; }
        public string Text { get; set; } = string.Empty;
        public string? SubText { get; set; }
        public bool ShowScale { get; set; }

        // Пълен буркан = 120%, защото над тях изпълнението не расте. Връща число от 0 до 1.
        public string Level => Math.Clamp(Percent / BonusCalculator.MaxCompletion, 0, 1).ToString("0.###", CultureInfo.InvariantCulture);
    }
}
