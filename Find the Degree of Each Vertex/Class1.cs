using System.Numerics;

namespace Find_the_Degree_of_Each_Vertex
{
    public static class Class1
    {
        // 3898. Find the Degree of Each Vertex
        static void Main(string[] args)
        {
            int[][] matrix = [[0, 1, 1], [1, 0, 1], [1, 1, 0]];

            var result = FindDegrees(matrix);

            Console.WriteLine(result);
            Console.ReadKey();
        }
        private static int[] FindDegrees(int[][] matrix)
        {
            int[] result = new int[matrix.Length];


            return result;
        }
    }
}
