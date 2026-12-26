using Entities = BonusPlus.Data.Entities;

namespace BonusPlus.ViewModels.Report
{
    // Един ред от класацията.
    public class RankingRowViewModel
    {
        public int Position { get; set; }
        public Entities.AnnualBonus Bonus { get; set; } = null!;
    }
}
