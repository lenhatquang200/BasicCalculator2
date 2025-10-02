using Xunit.Sdk;

namespace BasicCalculatorTest
{
    public class UnitTest1
    {
        [Theory]
        [InlineData(5, 3, 8)]
        [InlineData(-5, -3, -8)]
        [InlineData(-5, 3, -2)]
        [InlineData(5, -3, 2)]
        public void TestAdd(double a, double b, double expected)
        {
            var calculator = new BasicCalculator2.Calculator();
            var result = calculator.Add(a, b);
            Assert.Equal(expected, result);
        }
        [Theory]
        [InlineData(5, 3, 2)]
        [InlineData(-5, -3, -2)]
        [InlineData(-5, 3, -8)]
        [InlineData(5, -3, 8)]
        public void TestSubtract(double a, double b, double expected)
        {
            var calculator = new BasicCalculator2.Calculator();
            var result = calculator.Subtract(a, b);
            Assert.Equal(expected, result);
        }
        [Theory]
        [InlineData(5, 3, 15)]
        [InlineData(-5, -3, 15)]
        [InlineData(-5, 3, -15)]
        [InlineData(5, -3, -15)]
        public void TestMultiply(double a, double b, double expected)
        {
            var calculator = new BasicCalculator2.Calculator();
            var result = calculator.Multiply(a, b);
            Assert.Equal(expected, result);
        }
        [Theory]
        [InlineData(6, 3, 2)]
        [InlineData(-6, -3, 2)]
        [InlineData(-6, 3, -2)]
        [InlineData(6, -3, -2)]
        public void TestDivide(double a, double b, double expected)
        {
            var calculator = new BasicCalculator2.Calculator();
            var result = calculator.Divide(a, b);
            Assert.Equal(expected, result);
        }
        [Fact]
        public void TestDivideByZero()
        {
            var calculator = new BasicCalculator2.Calculator();
            Assert.Throws<DivideByZeroException>(() => calculator.Divide(5, 0));
        }
    }
}