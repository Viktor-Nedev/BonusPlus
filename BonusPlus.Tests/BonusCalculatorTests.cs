using BonusPlus.Services;

namespace BonusPlus.Tests
{
    public class BonusCalculatorTests
    {
        // Примерът от заданието: 1000 × 0,9 + 12 × 10 = 1020 лв.
        [Fact]
        public void CalculateBonus_ExampleFromAssignment_Returns1020()
        {
            decimal bonus = BonusCalculator.CalculateBonus(target: 200000, result: 180000, baseAmount: 1000, behaviorPoints: 12);

            Assert.Equal(1020m, bonus);
        }

        [Theory]
        [InlineData(180000, 90)]
        [InlineData(200000, 100)]
        [InlineData(300000, 150)]
        [InlineData(0, 0)]
        public void CalculateCompletion_ReturnsPercent(decimal result, decimal expected)
        {
            Assert.Equal(expected, BonusCalculator.CalculateCompletion(200000, result));
        }

        // Под 70% бонусът е 0, дори с много точки. Точно 70% вече носи бонус.
        [Theory]
        [InlineData(6999, 0)]
        [InlineData(7000, 1700)]
        public void CalculateBonus_AroundMinimum(decimal result, decimal expected)
        {
            Assert.Equal(expected, BonusCalculator.CalculateBonus(10000, result, 1000, 100));
        }

        // Изпълнение над 120% се брои за 120%.
        [Theory]
        [InlineData(11900, 1190)]
        [InlineData(12000, 1200)]
        [InlineData(12001, 1200)]
        [InlineData(50000, 1200)]
        public void CalculateBonus_AroundMaximum(decimal result, decimal expected)
        {
            Assert.Equal(expected, BonusCalculator.CalculateBonus(10000, result, 1000, 0));
        }

        [Fact]
        public void CalculateBonus_NegativePoints_ReduceBonus()
        {
            Assert.Equal(850m, BonusCalculator.CalculateBonus(100, 100, 1000, -15));
        }

        [Fact]
        public void CalculateBonus_NegativeTotal_ReturnsZero()
        {
            Assert.Equal(0m, BonusCalculator.CalculateBonus(100, 100, 100, -50));
        }

        [Fact]
        public void CalculateBonus_IsRoundedToTwoDecimals()
        {
            // 1000 × 100 / 120 = 833,333...
            Assert.Equal(833.33m, BonusCalculator.CalculateBonus(120, 100, 1000, 0));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void CalculateBonus_TargetNotPositive_Throws(decimal target)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => BonusCalculator.CalculateBonus(target, 100, 1000, 0));
        }

        [Fact]
        public void ToEuro_UsesFixedRate()
        {
            Assert.Equal(521.52m, BonusCalculator.ToEuro(1020m));
        }
    }
}
