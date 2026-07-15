namespace C_261_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*short number = 5;
            int[] array = new int[5] { 1, 2, 3, 4, (int)number };*/

            // Создание двумерного массива
            /*const int rows = 3, cols = 3;
            int[,] array = new int[rows, cols]
            {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
            };

            array[0, 1] = 42;
            Console.WriteLine(array[0, 1]);

            Console.WriteLine("\nДвумерный массив:");
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    Console.Write($"{array[i, j]}\t");
                }

                Console.WriteLine();
            }*/

            int[,] array = new int[2, 4];

            // Initialize
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    array[i, j] = Random.Shared.Next(-10, 10);
                }
            }

            // Output
            Console.WriteLine("Двумерный массив:");
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    Console.Write($"{array[i, j]}\t");
                }

                Console.WriteLine();
            }

            // Handler
            int sum = 0;
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    if (array[i, j] < 0)
                    {
                        sum += array[i, j];
                    }
                }
            }

            Console.WriteLine($"\nСумма отрицательных элементов двумерного массива: {sum}");
        }
    }
}
