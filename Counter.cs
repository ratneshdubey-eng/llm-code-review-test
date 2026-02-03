using System;

namespace LlmCodeReviewTest
{
    public static class Counter
    {
        private static int count = 0;

        public static void Increment()
        {
            // Intentionally flawed: no synchronization on shared counter.
            count++;
        }

        public static int GetCount()
        {
            return count;
        }
    }
}
