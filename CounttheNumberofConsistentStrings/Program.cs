using Microsoft.VisualBasic;

namespace CounttheNumberofConsistentStrings
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1684.Count the Number of Consistent Strings
            string[] input = new string[] { "cc", "acd", "b", "ba", "bac", "bad", "ac", "d" };
            string allowed = "cad";
            int result = MinFunktion(allowed, input);
            Console.WriteLine(result);
            Console.ReadKey();
        }

        public static int MinFunktion(string allowed, string[] words)
        {
            int x = words.Length;

            for (int i = 0; i < words.Length; i++)
            {
                List<char> inputChars = new List<char>();
                inputChars = words[i].ToList();

                bool[] test = new bool[inputChars.Count];

                for (int j = 0; j < inputChars.Count; j++)
                {
                    if (allowed.Contains(inputChars[j]))
                    {
                        test[j] = true;
                    }
                }

                if (test.Contains(false))
                {
                    x--;
                }
            }
            return x;
        }
    }
}
