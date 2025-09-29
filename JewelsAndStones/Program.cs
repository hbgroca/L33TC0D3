namespace JewelsAndStones
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string jewels = "aA", stones = "aAAbbbb";
            string jewels = "z", stones = "ZZ";

            var result = Test(jewels, stones);
            Console.WriteLine(result);
            Console.ReadKey();
        }

        static int Test(string jewels, string stones)
        {
            int OwnedJewels = 0;

            foreach (var letter in jewels)
            {
                var exists = stones.Count(x => x == letter);
                OwnedJewels += exists;
            }

            return OwnedJewels;
        }
    }
}
