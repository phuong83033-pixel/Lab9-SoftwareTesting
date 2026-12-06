using CalculatorApp;
using Xunit;

namespace BasicMathTests
{
    // Exercise 1 (xUnit version): inline data
    public class CalculatorTests
    {
        [Theory]
        [InlineData(1, 2, 3)]
        [InlineData(-1, -2, -3)]
        [InlineData(0, 0, 0)]
        [InlineData(int.MaxValue, 1, int.MinValue)]   // overflow wraps
        public void Add_MultipleValues_ReturnsCorrectSum(int a, int b, int expected) =>
            Assert.Equal(expected, new Calculator().Add(a, b));

        [Theory]
        [InlineData(5, 3, 2)]
        [InlineData(-5, -3, -2)]
        [InlineData(0, 0, 0)]
        [InlineData(int.MinValue, 1, int.MaxValue)]   // underflow wraps
        public void Subtract_MultipleValues_ReturnsCorrectDifference(int a, int b, int expected) =>
            Assert.Equal(expected, new Calculator().Subtract(a, b));

        [Theory]
        [InlineData(2, 3, 6)]
        [InlineData(-2, -3, 6)]
        [InlineData(0, 5, 0)]
        [InlineData(int.MaxValue, 1, int.MaxValue)]
        public void Multiply_MultipleValues_ReturnsCorrectProduct(int a, int b, int expected) =>
            Assert.Equal(expected, new Calculator().Multiply(a, b));

        [Theory]
        [InlineData(6, 3, 2)]
        [InlineData(-6, -3, 2)]
        [InlineData(0, 1, 0)]
        [InlineData(int.MaxValue, 1, int.MaxValue)]
        public void Divide_MultipleValues_ReturnsCorrectQuotient(int a, int b, double expected) =>
            Assert.Equal(expected, new Calculator().Divide(a, b));
    }
}
