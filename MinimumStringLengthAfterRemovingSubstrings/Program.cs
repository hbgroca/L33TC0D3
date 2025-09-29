namespace MinimumStringLengthAfterRemovingSubstrings
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 2696.Minimum String Length After Removing Substrings
            string s = "ABFCACDB";
            int result = MinFunktion(s);

            Console.WriteLine(result);
            Console.ReadKey();
        }

        static public int MinFunktion(string s)
        {
            string part1 = "AB";
            string part2 = "CD";

            //Console.WriteLine("Input: " + s);
            while (true)
            {
                bool clear = true;
                if (s.Contains(part1))
                {
                    s = s.Replace(part1, "");
                    clear = false;
                    //Console.WriteLine("Update: " + s);
                }
                if (s.Contains(part2))
                {
                    s = s.Replace(part2, "");
                    clear = false;
                    //Console.WriteLine("Update: " + s);
                }
                if (clear)
                {
                    break;
                }
            }
            //Console.WriteLine("Output: " + s);
            return s.Length;
        }
    }
}
