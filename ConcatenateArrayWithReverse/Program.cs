namespace ConcatenateArrayWithReverse
{
    internal class Program
    {
        // 3925. Concatenate Array With Reverse

        static void Main(string[] args)
        {
            int[] input = [1, 2, 3];
            //int[] input = [1];

            var result = ConcatWithReverse(input);

            foreach(int value in result)
            {
                Console.WriteLine(value);
            }

            Console.ReadKey();
        }


        private static int[] ConcatWithReverse(int[] nums)
        {
            int[] result = new int[nums.Length * 2];

            for(int i = 0; i < nums.Length; i++)
            {
                result[i] = nums[i];
                result[result.Length-1 - i] = nums[i];
            }

            return result;
        }
    }
}
