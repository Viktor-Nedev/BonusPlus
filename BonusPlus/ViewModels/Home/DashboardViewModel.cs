using Entities = BonusPlus.Data.Entities;

namespace BonusPlus.ViewModels.Home
{
    // Таблото, което вижда влезлият потребител.
    public class DashboardViewModel
    {
        public string FirstName { get; set; } = string.Empty;
        public List<DashboardCellViewModel> Cells { get; set; } = new List<DashboardCellViewModel>();
        public List<Entities.WorkEvent> LatestEvents { get; set; } = new List<Entities.WorkEvent>();

        // Само за служителя: последният му годишен бонус.
        public Entities.AnnualBonus? LatestBonus { get; set; }
    }
}
