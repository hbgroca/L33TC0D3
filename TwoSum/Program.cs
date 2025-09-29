namespace TwoSum
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1. Two Sum
            int[] input = { 3, 2, 4 };
            int target = 6;
            int[] result = MinFunktion(input, target);

            Console.WriteLine($"Result: {result[0]}, {result[1]}");
            Console.WriteLine(
                result != null
                ? $"Result: index {result[0]} and {result[1]} equals {input[result[0]] + input[result[1]]}"
                : "No two sum solution found."
            );
            Console.ReadKey();
        }

        public static int[] MinFunktion(int[] nums, int target)
        {
            int[] result = new int[2];
            for (int x = 0; x < nums.Length; x++)
            {
                // Console.WriteLine($"X: {x}");

                for (int i = 0; i < nums.Length; i++)
                {
                    // Console.WriteLine($"I: {i}");
                    // Console.WriteLine($"Jämnför nu: {nums[x]} mot { nums[i]}. Total: { nums[i] +  nums[x]}");
                    if (x == i)
                    {
                        // Console.WriteLine($"X OCH I Är samma. Skippar iteration");
                        continue;
                    }

                    if (nums[x] + nums[i] == target)
                    {
                        // result[0] = x;
                        // result[1] = i;
                        // Console.WriteLine($"Index: {result[0]} + {result[1]}");
                        return new[] { x, i };
                    }

                }
            }

            return null!;
        }
    }
}
