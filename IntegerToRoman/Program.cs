namespace IntegerToRoman
{
    internal class Program
    {

        // 12. Integer to Roman

        static void Main(string[] args)
        {
            int input = 3999;

            var result = IntToRoman(input);

            Console.WriteLine(result);
            Console.ReadKey();
        }


        private static string IntToRoman(int number)
        {
            string result = "";

            /* 
            1000 = M
            500 = D
            100 = C
            50 = L
            10 = X
            5 = V
            1 = I

            Except:
            9 = IX
            4 = IV
            */
            while (true)
            {
                if(number >= 1000)
                {
                    result = $"{result}M";
                    number -= 1000 ;
                }
                else if(number >= 900 && number < 1000)
                {
                    result = $"{result}CM";
                    number -= 900 ;
                }
                else if(number >= 500)
                {
                    result = $"{result}D";
                    number -= 500 ;
                }
                else if (number >= 400 && number < 500)
                {
                    result = $"{result}CD";
                    number -= 400;
                }
                else if (number >= 100)
                {
                    result = $"{result}C";
                    number -= 100;
                }
                else if (number >= 90 && number < 100)
                {
                    result = $"{result}XC";
                    number -= 90;
                }
                else if (number >= 50)
                {
                    result = $"{result}L";
                    number -= 50;
                }
                else if (number >= 40 && number < 50)
                {
                    result = $"{result}XL";
                    number -= 40;
                }


                else if (number >= 10)
                {
                    result = $"{result}X";
                    number -= 10;
                }
                else if (number == 9)
                {
                    result = $"{result}IX";
                    number -= 9;
                }
                else if (number == 8)
                {
                    result = $"{result}VIII";
                    number -= 8;
                }
                else if (number == 7)
                {
                    result = $"{result}VII";
                    number -= 7;
                }
                else if (number == 6)
                {
                    result = $"{result}VI";
                    number -= 6;
                }


                else if (number == 5)
                {
                    result = $"{result}V";
                    number -= 5;
                }
                else if (number == 4)
                {
                    result = $"{result}IV";
                    number -= 4;
                }
                else if (number == 3)
                {
                    result = $"{result}III";
                    number -= 3;
                }
                else if (number == 2)
                {
                    result = $"{result}II";
                    number -= 2;
                }
                else if (number == 1)
                {
                    result = $"{result}I";
                    number -= 1;
                }

                if (number == 0)
                    break;
                Console.WriteLine($"Rommerska siffror: {result}, värde kvar: {number}");
            }
            return result;
        }
    }
}
