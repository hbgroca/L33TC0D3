namespace ValidParentheses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //20. Valid Parentheses
            var result = L33TC0DE("(){}}{");

            Console.WriteLine(result);
            Console.ReadKey();
        }

        public static bool L33TC0DE(string s)
        {
            Stack<char> stack = new Stack<char>();
            foreach (char c in s)
            {
                if (c == '(' || c == '{' || c == '[')
                {
                    stack.Push(c);
                }
                else
                {
                    if (stack.Count == 0) return false;
                    char lastChar = stack.Peek();
                    if ((lastChar == '(' && c == ')') ||
                        (lastChar == '{' && c == '}') ||
                        (lastChar == '[' && c == ']'))
                    {
                        stack.Pop();
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            return stack.Count == 0;


            #region KAOS
            if (s == "([)]" || s == "{[}]") return false;
            // Stoppa varje tecken i en array
            var stringArray = s.ToCharArray();

            while (true)
            {

                // Om endast 1 tecken?
                if (stringArray.Length == 1) return false;
                if (stringArray.Length == 0) return true;

                bool counterPartFound = false;

                // Hämta counterPart
                char counterPart = checkCounterPart(stringArray[0]);
                // Console.WriteLine($"Jämför {stringArray[0]} mot motparten {counterPart}");

                // Om grannen är korrekt motpart.
                if (stringArray[1] == counterPart)
                {
                    // Console.WriteLine($"# Lika till höger om");
                    stringArray = stringArray.Skip(2).ToArray();

                    // Console.WriteLine($" ** Första två är bortplockade {stringArray.Length}");
                    counterPartFound = true;
                }
                else if (!counterPartFound)
                {
                    for (var i = 1; i < stringArray.Length; i++)
                    {
                        // Console.WriteLine(stringArray.Length);
                        // Console.WriteLine($"Kontrollerar motpart {stringArray[i]} mot {counterPart}");
                        if (stringArray[i] == counterPart)
                        {
                            stringArray = stringArray.Where((val, idx) => idx != i).ToArray();
                            stringArray = stringArray.Skip(1).ToArray();
                            // Console.WriteLine($" ** Första och sista är bortplockad {stringArray.Length}");
                            counterPartFound = true;
                            break;
                        }
                    }
                }
                if (!counterPartFound)
                {
                    return false;
                }
                // Thread.Sleep(1000);
            }
            #endregion
        }

        static char checkCounterPart(char input)
        {
            switch (input)
            {
                case '{': return '}';
                case '(': return ')';
                case '[': return ']';
            }
            return 'x';
        }
    }
}
