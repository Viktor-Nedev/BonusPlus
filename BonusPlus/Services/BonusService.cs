using BonusPlus.Common.Enums;
using BonusPlus.Data;
using BonusPlus.Data.Entities;

namespace BonusPlus.Services
{
    // Връзката между събитията и годишните бонуси.
    public class BonusService
    {
        private readonly ApplicationDbContext _context;

        public BonusService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Сбор от точките на всички събития на служителя през годината.
        public int GetBehaviorPoints(string employeeId, int year)
        {
            return _context.WorkEvents
                .Where(e => e.EmployeeId == employeeId && e.Date.Year == year)
                .Sum(e => e.TotalPoints);
        }

        // Попълва трите полета, които се изчисляват автоматично. Не записва в базата.
        public void Calculate(AnnualBonus bonus)
        {
            decimal completion = BonusCalculator.CalculateCompletion(bonus.Target, bonus.Result);

            // Закръгля се надолу, за да не се показва 70%, когато изпълнението е 69,999%.
            bonus.CompletionPercent = Math.Round(completion, 2, MidpointRounding.ToZero);
            bonus.BehaviorPoints = GetBehaviorPoints(bonus.EmployeeId, bonus.Year);
            bonus.BonusAmount = BonusCalculator.CalculateBonus(bonus.Target, bonus.Result, bonus.BaseAmount, bonus.BehaviorPoints);
        }

        // Извиква се след всяка промяна на събитие, за да е винаги верен бонусът.
        public void RecalculateYear(string employeeId, int year)
        {
            AnnualBonus? bonus = _context.AnnualBonuses
                .FirstOrDefault(b => b.EmployeeId == employeeId && b.Year == year);

            if (bonus == null || bonus.IsLocked)
                return;

            Calculate(bonus);
            _context.SaveChanges();
        }

        // Когато бонусът е одобрен или изплатен, събитията за тази година не се променят.
        public bool IsYearLocked(string employeeId, int year)
        {
            return _context.AnnualBonuses.Any(b => b.EmployeeId == employeeId && b.Year == year
                && (b.Status == BonusStatus.Approved || b.Status == BonusStatus.Paid));
        }

        // Позволените следващи статуси. Отхвърленият бонус става отново
        // „изчислен“, когато администраторът го редактира.
        public static List<BonusStatus> GetNextStatuses(BonusStatus status)
        {
            switch (status)
            {
                case BonusStatus.Calculated:
                    return new List<BonusStatus> { BonusStatus.Approved, BonusStatus.Rejected };
                case BonusStatus.Approved:
                    return new List<BonusStatus> { BonusStatus.Paid };
                default:
                    return new List<BonusStatus>();
            }
        }
    }
}
