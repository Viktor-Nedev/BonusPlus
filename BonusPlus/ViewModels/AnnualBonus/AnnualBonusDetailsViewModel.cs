using BonusPlus.Common.Enums;
using Entities = BonusPlus.Data.Entities;

namespace BonusPlus.ViewModels.AnnualBonus
{
    // Бонусът заедно със събитията, от които идват точките му.
    public class AnnualBonusDetailsViewModel
    {
        public Entities.AnnualBonus Bonus { get; set; } = null!;
        public List<Entities.WorkEvent> WorkEvents { get; set; } = new List<Entities.WorkEvent>();
        public List<BonusStatus> NextStatuses { get; set; } = new List<BonusStatus>();
    }
}
