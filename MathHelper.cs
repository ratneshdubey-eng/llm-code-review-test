using System;

namespace LlmCodeReviewTest
{
    public class MathHelper
    {
        public double Average(int[] numbers)
        {
            // Intentionally flawed: does not check if numbers array is empty,
            // leading to divide by zero when numbers.Length is zero.
            int sum = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                sum += numbers[i];
            }
            return (double)sum / numbers.Length;
        }
    }
}
