using System.ComponentModel;

namespace BonusPlus.ViewModels.Report
{
    public class ReportViewModel
    {
        [DisplayName("Година")]
        public int Year { get; set; }

        public List<DepartmentTotalViewModel> Departments { get; set; } = new List<DepartmentTotalViewModel>();
        public List<RankingRowViewModel> Ranking { get; set; } = new List<RankingRowViewModel>();

        public decimal Total => Departments.Sum(d => d.Total);
        public decimal LargestTotal => Departments.Max(d => d.Total);
    }
}
