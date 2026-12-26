using BonusPlus.Common.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace BonusPlus.Data.Entities
{
    public class AnnualBonus
    {
        public int Id { get; set; }

        public string EmployeeId { get; set; } = string.Empty;
        public ApplicationUser Employee { get; set; } = null!;

        public int Year { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Target { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Result { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BaseAmount { get; set; }

        // Следващите три полета се изчисляват от системата.
        [Column(TypeName = "decimal(18,2)")]
        public decimal CompletionPercent { get; set; }

        public int BehaviorPoints { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BonusAmount { get; set; }

        public BonusStatus Status { get; set; }

        // Одобрен или изплатен бонус не може да се редактира и изтрива.
        // Няма set, затова EF Core не създава колона за него.
        public bool IsLocked => Status == BonusStatus.Approved || Status == BonusStatus.Paid;
    }
}
