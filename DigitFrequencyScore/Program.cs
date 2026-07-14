namespace DigitFrequencyScore
{
    internal class Program
    {
        // 3945. Digit Frequency Score

        static void Main(string[] args)
        {
            int input = 39;

            int result = L33TC0DE(input);

            Console.WriteLine(result);
            Console.ReadKey();
        }

        public static int L33TC0DE(int n)
        {
            int sum = 0;
            int[] counts = new int[10];

            char[] value = n.ToString().ToCharArray();

            // Count times used
            for (int i = 0; i < value.Length; i++)
            {
                int.TryParse(value[i].ToString(), out int number);
                counts[number] += 1;
            }

            // Sum
            for (int i = 0; i < counts.Length; i++)
            {
                sum += counts[i] * i;
            }

            return sum;
        }
    }
}
