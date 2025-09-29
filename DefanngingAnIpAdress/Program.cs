namespace DefanngingAnIpAdress
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string ipadress = "255.100.50.0";

            var result = test(ipadress);

            Console.WriteLine(result);
            Console.ReadKey();
        }

        static string test(string adress)
        {
            string newstring = adress.Replace(".","[.]");
            return newstring;
        }
    }
}
