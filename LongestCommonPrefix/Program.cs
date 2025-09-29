namespace LongestCommonPrefix
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
                Write a function to find the longest common prefix string amongst an array of strings.

                If there is no common prefix, return an empty string "".

                Example 1:

                Input: strs = ["flower","flow","flight"]
                Output: "fl"
                Example 2:

                Input: strs = ["dog","racecar","car"]
                Output: ""
                Explanation: There is no common prefix among the input strings.
            */

            //14. Longest Common Prefix
            string[] strs = { "flower", "flow", "flight" };
            string result = Code(strs);

            Console.WriteLine($"Longest common prefix: {result}");
            Console.ReadKey();  

        }

        public static string Code(string[] strs)
        {
            if (strs == null || strs.Length == 0) return "";

            // Order the array by string length
            strs = strs.OrderBy(s => s.Length).ToArray();

            string shortestWord = strs[0];

            string[] prefixes = new string[shortestWord.Length];

            Console.WriteLine($"Antal prefixes: {prefixes.Length}");

            for (int i = 1; i < prefixes.Length + 1; i++)
            {
                prefixes[i - 1] = shortestWord.Substring(0, i);

                Console.WriteLine("- " + prefixes[i - 1]);
            }

            string foundPrefix = "";

            for (int i = 0; i < prefixes.Length; i++)
            {
                Console.WriteLine($"Kontrollerar prefix: {prefixes[i]}");
                bool[] checks = new bool[strs.Length];
                checks[0] = true;

                for (int j = 0; j < strs.Length; j++)
                {
                    checks[j] = strs[j].StartsWith(prefixes[i]);
                }
                ;

                foreach (var item in checks)
                {
                    Console.WriteLine(item);
                }

                if (checks.Contains(false))
                {
                    Console.WriteLine($"! Prefix {prefixes[i]} finns inte med i dom andra orden");

                    for (int j = 0; j < strs.Length; j++)
                    {
                        Console.WriteLine($"{strs[j]}: {checks[j]}");
                    }
                    break;
                }
                else
                {
                    foundPrefix = prefixes[i];
                    Console.WriteLine($"Prefix hittades i alla orden: {foundPrefix}");
                }
                ;
                Console.WriteLine($"");
            };

            return foundPrefix;
        }
        
    }
}
