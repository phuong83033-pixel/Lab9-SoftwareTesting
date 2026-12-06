using BasicMath;
using Xunit;

namespace BasicMathTests
{
    // Exercise 1: BasicMaths (double) with EP and BVA test cases
    public class BasicMathsTests
    {
        private readonly BasicMaths bm = new BasicMaths();

        [Theory]
        [InlineData(1, 1, 2)]                                          // EP: positive
        [InlineData(-1, -1, -2)]                                       // EP: negative
        [InlineData(0, 0, 0)]                                          // EP: zero
        [InlineData(int.MaxValue, 1, (double)int.MaxValue + 1)]        // BVA: upper
        [InlineData(int.MinValue, -1, (double)int.MinValue - 1)]       // BVA: lower
        public void Test_AddMV(int a, int b, double expected) =>
            Assert.Equal(expected, bm.Add(a, b));

        [Theory]
        [InlineData(5, 3, 2)]
        [InlineData(-5, -3, -2)]
        [InlineData(0, 0, 0)]
        [InlineData(int.MaxValue, -1, (double)int.MaxValue + 1)]
        [InlineData(int.MinValue, 1, (double)int.MinValue - 1)]
        public void Test_SubtractMV(int a, int b, double expected) =>
            Assert.Equal(expected, bm.Subtract(a, b));

        [Theory]
        [InlineData(2, 3, 6)]
        [InlineData(-2, -3, 6)]
        [InlineData(0, 5, 0)]
        [InlineData(int.MaxValue, 2, (double)int.MaxValue * 2)]
        [InlineData(int.MinValue, 2, (double)int.MinValue * 2)]
        public void Test_MultiplyMV(int a, int b, double expected) =>
            Assert.Equal(expected, bm.Multiply(a, b));

        [Theory]
        [InlineData(6, 3, 2)]
        [InlineData(-6, -3, 2)]
        [InlineData(0, 1, 0)]
        [InlineData(1, 2, 0.5)]
        [InlineData(int.MaxValue, 1, int.MaxValue)]
        public void Test_DivideMV(int a, int b, double expected) =>
            Assert.Equal(expected, bm.Divide(a, b));

        [Fact]
        public void Test_DivideByZero_Throws() =>
            Assert.Throws<DivideByZeroException>(() => bm.Divide(1, 0));
    }
}
