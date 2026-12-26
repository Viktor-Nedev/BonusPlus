using BonusPlus.Common.Enums;

namespace BonusPlus.ViewModels.Report
{
    // Един отдел от справката: колко бонуса има и колко струват общо.
    public class DepartmentTotalViewModel
    {
        public Department Department { get; set; }
        public int BonusesCount { get; set; }
        public decimal Total { get; set; }
    }
}
