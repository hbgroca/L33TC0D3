namespace LengthOfLastWord
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 58.Length of Last Word
            string input = "   fly me   to   the moon  ";
            int result = MinFunktion(input);

            Console.WriteLine(result);
            Console.ReadKey();
        }

        public static int MinFunktion(string s)
        {
            string[] words = s.Trim().Split(' ');
            if (words.Length == 0)
            {
                return 0;
            }
            return words[words.Length - 1].Length;
        }
    }
}
