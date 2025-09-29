namespace SumOFAllSubsetXORtotals
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 1, 3 };
            //int[] nums = { 5, 1, 6 };
            //int[] nums = { 3, 2, 1, 5 };

            var result = test(nums);
            Console.WriteLine($"result: {result}");
            Console.ReadKey();
        }

        static int test(int[] nums)
        {
            int subsetXOR = 0;

            int numbers = nums.Length;
            int totalSubsets = 1 << numbers;
            for (int i = 0; i < totalSubsets; i++)
            {
                int currentXOR = 0;
                for (int j = 0; j < numbers; j++)
                {
                    if ((i & (1 << j)) != 0)
                    {
                        currentXOR ^= nums[j];
                    }
                }
                subsetXOR += currentXOR;
            }
            return subsetXOR;
        }
    }
}
