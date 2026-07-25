namespace C_261_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*int randomNumber = GenerateRandomNumber();

            Console.WriteLine(randomNumber);

            int x = 5, y = 10;
            int sum = Sum(x, y);

            Console.WriteLine(sum);
            Console.WriteLine(Sum(42, 6));*/

            // Console.WriteLine(Sum(15.5, 23)); // Порядок передачи параметров в метод ВАЖЕН!

            // Задача 1

            /*int start = 3;
            int end = 7;

            PrintNumberSquares(start, end);

            start = 11;
            end = 20;

            PrintNumberSquares(start, end);

            start = 101;
            end = 150;

            PrintNumberSquares(start, end);*/

            /*int value = -15;

            if (IsPositive(value))
            {
                Console.WriteLine($"Число {value} - положительное");
            }
            else
            {
                Console.WriteLine($"Число {value} - отрицательное");
            }*/

            int size = 10;
            int[] arr1 = new int[size];

            size = 15;
            int[] arr2 = new int[size];

            RandomFillArray(arr1);
            RandomFillArray(arr2);
        }

        static void RandomFillArray(int[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = Random.Shared.Next(1, 101);
            }
        }

        static void Method()
        {
            int number; // Область видимости переменной с момента создания до конца метода

            while (true)
            {
                // int number; // Область видимости этой переменной с момента ее создания до конца цикла
                if (!int.TryParse(Console.ReadLine(), out number))
                {
                    Console.WriteLine("Error");
                    continue;
                }

                break;
            }

            Console.WriteLine(number);
        }

        /*static void PrintNumberSquares(int start, int end)
        {
            for (int i = start; i <= end; i++)
            {
                Console.WriteLine(i * i);
            }
        }*/

        /*static bool IsPositive(int value)
        {
            return value > 0;
        }*/

        /*static int GenerateRandomNumber()
        {
            int value = Random.Shared.Next();

            return value;
        }*/

        /*static double Sum(double left, int right)
        {
            return left + right;
        }*/
    }
}
