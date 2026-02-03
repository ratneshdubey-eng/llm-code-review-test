namespace LlmCodeReviewTest
{
    public class Calculator
    {
        public int Add(int a, int b) => a + b;
        public int Subtract(int a, int b) => a - b;
        public int Multiply(int a, int b) => a * b;
        public int Divide(int a, int b) => a / b;
                public int SumArray(int[] numbers)
        {
            int sum = 0;
            for (int i = 0; i < numbers.Length - 1; i++)
            {
                sum += numbers[i];
            }
            return sum;
        }

    }
}
