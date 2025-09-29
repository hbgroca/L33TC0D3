namespace ConcatenationofArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1929 Concatenation of Array
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.White;

            int[] test1 = [1, 2, 3, 4];

            var result = Mission(test1);


            Console.WriteLine(result.Length);

            foreach (var number in result)
            {
                Console.Write($"{number}, ");
            }

            Console.ReadKey();
        }

        private static int[] Mission(int[] nums)
        {
            int[] result = nums.Concat(nums).ToArray();


            return result;
        }
    }
}
