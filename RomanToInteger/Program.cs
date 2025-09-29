namespace RomanToInteger
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //13. Roman to Integer
            string input = "MCMXCIV";
            int result = L33TC0DE(input);

            Console.WriteLine(result);
            Console.ReadKey();
        }

        public static int L33TC0DE(string s)
        {
            int sum = 0;
            for (int i = 0; i < s.Length; i++)
            {
                switch (s[i])
                {
                    case 'I':
                        {
                            try
                            {
                                if (s[i + 1] == 'V' || s[i + 1] == 'X')
                                {
                                    sum -= 1;
                                    break;
                                }
                            }
                            catch (Exception e)
                            {
                                // Console.WriteLine(e);
                                // throw;
                            }

                            sum += 1;
                            break;
                        }
                        ;
                    case 'V':
                        {
                            sum += 5;
                            break;
                        }
                        ;
                    case 'X':
                        {
                            try
                            {
                                if (s[i + 1] == 'L' || s[i + 1] == 'C')
                                {
                                    sum -= 10;
                                    break;
                                }
                            }
                            catch (Exception e)
                            {
                                // Console.WriteLine(e);
                                // throw;
                            }

                            sum += 10;
                            break;
                        }
                        ;
                    case 'L':
                        {
                            sum += 50;
                            break;
                        }
                        ;
                    case 'C':
                        {
                            try
                            {
                                if (s[i + 1] == 'D' || s[i + 1] == 'M')
                                {
                                    sum -= 100;
                                    break;
                                }
                            }
                            catch (Exception e)
                            {
                                // Console.WriteLine(e);
                                // throw;
                            }
                            sum += 100;
                            break;
                        }
                        ;
                    case 'D':
                        {
                            sum += 500;
                            break;
                        }
                        ;
                    case 'M':
                        {
                            sum += 1000;
                            break;
                        }
                        ;
                }
            }
            return sum;
        }
    }
}
