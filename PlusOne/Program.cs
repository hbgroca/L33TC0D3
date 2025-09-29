namespace PlusOne
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 66.Plus One
            int[] digits = { 7, 2, 8, 5, 0, 9, 1, 2, 9, 5, 3, 6, 6, 7, 3, 2, 8, 4, 3, 7, 9, 5, 7, 7, 4, 7, 4, 9, 4, 7, 0, 1, 1, 1, 7, 9, 9, 9, 9 };
            int[] result = MinFunktion(digits);

            foreach (var item in result)
            {
                Console.Write(item);
            }

            Console.ReadKey();
        }

        static public int[] MinFunktion(int[] digits)
        {
            int[] clone = (int[])digits.Clone();

            int antalNior = 0;
            for (int i = clone.Length - 1; i >= 0; i--)
            {
                Console.WriteLine("Checking " + clone[i]);
                if (clone[i] != 9)
                {
                    break;
                }
                else { antalNior++; }
            }

            string s = "";
            if (clone.Length == antalNior)
            {
                s = "9";
            }
            else
            {
                for (int i = clone.Length - (antalNior + 1); i < clone.Length; i++)
                {
                    s += clone[i];
                }
            }

            int z = int.Parse(s);
            z++;

            string y = z.ToString();
            int[] temp = new int[antalNior + 1];

            for (int i = 0; i < y.Length; i++)
            {
                temp[i] = int.Parse(y[i].ToString());
                Console.WriteLine("Temp: " + temp[i]);
            }

            if (temp.Length > clone.Length)
            {
                return temp;
            }
            else
            {
                for (int i = clone.Length - 1; i >= (clone.Length - (antalNior + 1)); i--)
                {
                    int m = 1;
                    clone[i] = temp[(temp.Length - 1) - (clone.Length - 1) + i];
                    m++;
                }
            }


            // Returnera arrayen
            return clone;
        }
    }
}
