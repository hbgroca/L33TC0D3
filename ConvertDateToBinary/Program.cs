using System.Text;

namespace ConvertDateToBinary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string date = "2080-02-29";
            string date = "1900-01-01";
            var result = Test(date);

            Console.WriteLine(result);
            Console.ReadKey();
        }


        static string Test(string date)
        {
            var dates = date.Split('-');
            string binaryY = Convert.ToString(ushort.Parse(dates[0]), 2);
            string binaryM = Convert.ToString(ushort.Parse(dates[1]), 2);
            string binaryD = Convert.ToString(ushort.Parse(dates[2]), 2);

            string result = $"{binaryY}-{binaryM}-{binaryD}";

            return result;
        }
    }
}
