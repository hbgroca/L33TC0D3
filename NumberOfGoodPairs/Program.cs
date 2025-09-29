namespace NumberOfGoodPairs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1512. Number of Good Pairs


            //int[] test = [1, 2, 3, 1, 1, 3];
            int[] test = [1, 2, 3, 1, 1, 3];

            var result = TestMethod(test);


            Console.WriteLine(result);

            Console.ReadKey();
        }

        private static int TestMethod(int[] nums)
        {
            int pairs = 0;

            for (int i = 0; i < nums.Length-1; i++)
            {

                for (int j = i + 1; j < nums.Length; j++)
                {
                    if(nums[j] == nums[i])
                        pairs++;
                }
            }

            return pairs;
        }
    }
}
