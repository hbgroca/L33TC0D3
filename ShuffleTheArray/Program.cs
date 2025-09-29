using System.Linq;

namespace ShuffleTheArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1470 Shuffle The Array
            Console.WriteLine("Running test");
            int[] nums = [2, 5, 1, 3, 4, 7];
            int n = 3;

            var result = TestMethod(nums, n);

            foreach (var number in result)
            {
                Console.Write($"{number}, ");
            }

            Console.ReadKey();
        }

        public static int[] TestMethod(int[] nums, int n)
        {
            int[] result = Array.Empty<int>();
            var y = nums.TakeLast(n).ToArray();

            for (int i = 0; i < n; i++)
            {
                result = result.Append(nums[i]).ToArray();
                result = result.Append(y[i]).ToArray();
            }

            return result;
        }
    }
}
