namespace CalculatorApp
{
    // Integer calculator. Arithmetic is unchecked, so int overflow wraps around
    // (int.MaxValue + 1 == int.MinValue), which is what the lab's boundary tests expect.
    public class Calculator
    {
        public int Add(int a, int b) => unchecked(a + b);
        public int Subtract(int a, int b) => unchecked(a - b);
        public int Multiply(int a, int b) => unchecked(a * b);

        public double Divide(int a, int b)
        {
            if (b == 0)
                throw new DivideByZeroException("Division by zero is not allowed.");
            return (double)a / b;
        }
    }
}
