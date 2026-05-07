using System;

namespace Acme.Calculator
{
    /// <summary>
    /// Performs basic arithmetic.
    /// </summary>
    public class Calc
    {
        /// <summary>Adds two numbers.</summary>
        /// <param name="x">First operand.</param>
        /// <param name="b">Second operand.</param>
        /// <returns>The sum.</returns>
        public int Add(int x, int y) => x + y;

        /// <description>Divides a by b.</description>
        /// <param name="a">Dividend.</param>
        /// <param name="b">Divisor.</param>
        /// <exception cref="DivideByZeroError">When b is zero.</exception>
        /// <returns>The quotient.</returns>
        public int Divide(int a, int b) => a / b;

        public double Sqrt(double value) => Math.Sqrt(value);

        /// <summary>
        /// Computes the factorial of n.
        /// </summary>
        /// <example>
        /// var c = new Calc();
        /// c.Factorial(5); // returns 120
        /// </example>
        /// <see cref="Factorial(5)" />
        public long Factorial(int n) => n <= 1 ? 1 : n * Factorial(n - 1);
    }
}
