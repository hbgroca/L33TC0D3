namespace ConvertTheTemperature
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double celsius = 36.50;
            //double celsius = 122.11;
            var result = test(celsius);

            foreach (var item in result)
            {
                Console.WriteLine(item);
            }

            Console.ReadKey();
        }

        static double[] test(double celsius)
        {
            double farenheit = Math.Round(celsius * 1.80 + 32.00, 5);
            double kelvin = Math.Round((celsius + 273.15),5);



            return new double[] { kelvin, farenheit };
        }
    }
}
