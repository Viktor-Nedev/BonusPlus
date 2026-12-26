using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BonusPlus.Data.Entities
{
    // Казва се WorkEvent, а не Event, защото event е запазена дума в C#.
    public class WorkEvent
    {
        public int Id { get; set; }

        public string EmployeeId { get; set; } = string.Empty;
        public ApplicationUser Employee { get; set; } = null!;

        public int EventTypeId { get; set; }
        public EventType EventType { get; set; } = null!;

        [Column(TypeName = "date")]
        public DateTime Date { get; set; }

        public int Quantity { get; set; }

        [StringLength(500)]
        public string? Comment { get; set; }

        // Кой е записал събитието.
        public string CreatedById { get; set; } = string.Empty;
        public ApplicationUser CreatedBy { get; set; } = null!;

        // Точки на вида събитие × количество. Пази се при записа, за да не се
        // променят старите събития, ако администраторът смени точките на вида.
        public int TotalPoints { get; set; }
    }
}
