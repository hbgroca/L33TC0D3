namespace FinalValueOfVariableAfterPerformingOperations
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 2011 Final Value Of Variable After Performing Operations
            string[] test = ["--X", "X++", "X++"];

            var result = TestMethod(test);

            Console.WriteLine(result);
            Console.ReadKey();
        }


        private static int TestMethod(string[] operations)
        {
            int result = 0;

            foreach (var operation in operations)
            {
                if(operation == "X++" ||  operation == "++X")
                {
                    result++;
                    continue;
                }

                if(operation == "X--" || operation == "--X")
                {
                    result--;
                } 
            }

            return result;
        }
    }
}
