namespace PalindromeNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //9. Palindrome Number
            int input = -121;
            bool result = L33TC0DE(input);

            Console.WriteLine(result);
            Console.ReadKey();
        }

        public static bool L33TC0DE(int x)
        {
            string converted = x.ToString();
            for (int i = 0; i < converted.Length; i++)
            {
                string left = converted[i].ToString();
                string right = converted[(converted.Length - 1) - i].ToString();
                if (left != right)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
