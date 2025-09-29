namespace FindTheIndexOfTheFirstOccerrenceInAString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //28. Find the Index of the First Occurrence in a String
            string haystack = "hello";
            string needle = "ll";
            int result = MinFunktion(haystack, needle);

            Console.WriteLine(result);
            Console.ReadKey();
        }

        public static int MinFunktion(string haystack, string needle)
        {
            if (needle == "")
            {
                return 0;
            }
            if (haystack.Contains(needle))
            {
                return haystack.IndexOf(needle);
            }
            else
            {
                return -1;
            }
        }
    }
}
