namespace BuildArrayFromPermutation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] test1 = { 0, 2, 1, 5, 3, 4 };
            //int[] test1 = { 5, 0, 1, 2, 3, 4 };

            var result = Mission(test1);

            Console.WriteLine("Result below: ");
            foreach (var number in result)
            {
                Console.Write(number);
            }

            Console.ReadKey();
        }



        private static int[] Mission(int[] nums)
        {
            int[] numbers = new int[nums.Length];
            for (int i = 0; i < nums.Length; i++)
            {
                numbers[i] = nums[nums[i]];
            }

            return numbers;
        }
    }
}
