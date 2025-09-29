namespace TransformArrayByParity
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] test = [4, 3, 2, 1];
            int[] test = [1, 5, 1, 4, 2];

            var result = TestMethod(test);

            foreach (var number in result)
            {
                Console.WriteLine(number);

            }

            Console.ReadKey();
        }

        public static int[] TestMethod(int[] nums)
        {
            for (int i = 0; i < nums.Length; i++)
            {
                if (int.IsEvenInteger(nums[i]))
                {
                    nums[i] = 0;
                }else
                    nums[i] = 1;
            }
            
            return nums.OrderBy(x => x).ToArray();
        }
    }
}
