using System.ComponentModel.DataAnnotations;

namespace BonusPlus.Data.Entities
{
    public class EventType
    {
        public int Id { get; set; }

        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // Положително или отрицателно цяло число.
        public int Points { get; set; }

        public bool IsActive { get; set; }

        public ICollection<WorkEvent> WorkEvents { get; set; } = new List<WorkEvent>();
    }
}
