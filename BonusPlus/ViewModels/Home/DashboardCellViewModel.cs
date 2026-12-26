namespace BonusPlus.ViewModels.Home
{
    // Една килийка от таблото: число, надпис и връзка към съответния списък.
    public class DashboardCellViewModel
    {
        public string Value { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;

        // Оцветява килийката, когато има нещо за вършене.
        public bool NeedsAttention { get; set; }
    }
}
