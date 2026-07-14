namespace FindTheDegreeOfEachVertex2
{
    internal class Program
    {
        //3898. Find the Degree of Each Vertex

        static void Main(string[] args)
        {
            int[][] matrix = [[0, 1, 1], [1, 0, 1], [1, 1, 0]];
            //int[][] matrix = [[0, 1, 0], [1, 0, 0], [0, 0, 0]];
            //int[][] matrix = [[0]];

            var result = FindDegrees(matrix);

            Console.WriteLine(result);
            Console.ReadKey();
        }


        private static int[] FindDegrees(int[][] matrix)
        {
            int[] result = new int[matrix.Length];

            for(int i = 0; i < matrix.Length; i++)
            {
                foreach(int n in matrix[i])
                {
                    Console.WriteLine(n);
                    if(n == 1)
                    {
                        result[i] += 1;
                    }
                }
            }

            return result;
        }
    }
}
