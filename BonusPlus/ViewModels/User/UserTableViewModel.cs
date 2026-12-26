using BonusPlus.Common.BaseModels;
using BonusPlus.Common.Enums;
using System.ComponentModel;

namespace BonusPlus.ViewModels.User
{
    public class UserTableViewModel : BaseTableViewModel<UserRowViewModel>
    {
        [DisplayName("Име или имейл")]
        public string? Search { get; set; }

        [DisplayName("Роля")]
        public string? Role { get; set; }

        [DisplayName("Отдел")]
        public Department? Department { get; set; }

        [DisplayName("Състояние")]
        public bool? IsActive { get; set; }
    }
}
