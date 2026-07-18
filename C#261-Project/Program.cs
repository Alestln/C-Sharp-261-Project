namespace C_261_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Console.Write("Введите число: ");
            // int number = int.Parse(Console.ReadLine());

            /*int number;
            while (true)
            {
                Console.Write("Введите число: ");
                bool result = int.TryParse(Console.ReadLine(), out number);

                if (!result)
                {
                    Console.WriteLine("Введите целое число!\n");
                    continue;
                }

                if (number < 1000 || number > 9999)
                {
                    Console.WriteLine("Введите четырехзначное число!\n");
                    continue;
                }

                break;
            }

            Console.WriteLine($"Вы ввели число: {number}");

            int count = 0;

            for (int i = number; i != 0; i /= 10)
            {
                int digit = i % 10;
                count++;
            }

            Console.WriteLine($"Количество цифр числа: {count}");

            Console.ReadKey();*/

            // Задача
            // N - количество игроков
            // Игрок 1 - 123
            // Игрок 2 - 1100
            // Игрок 3 - 2

            int playersCount;
            while (true)
            {
                Console.Write("Введите количество игроков: ");
                if (!int.TryParse(Console.ReadLine(), out playersCount))
                {
                    Console.WriteLine("Введите число!\n");
                    continue;
                }

                if (playersCount < 0)
                {
                    Console.WriteLine("Количество игроков должно быть больше 0!\n");
                    continue;
                }

                break;
            }

            int[] scores = new int[playersCount];

            // Initialization
            for (int i = 0; i < scores.Length; i++)
            {
                scores[i] = Random.Shared.Next(2, 251);
            }

            for (int i = 0; i < scores.Length; i++)
            {
                Console.WriteLine($"Игрок #{i + 1}: {scores[i]}");
            }

            // Вычисления
            int maxScore = scores[0];
            int playerNumber = 1;

            for (int i = 1; i < scores.Length; i++)
            {
                if (scores[i] > maxScore)
                {
                    maxScore = scores[i];
                    playerNumber = i + 1;
                }
            }

            Console.WriteLine($"У игрока #{playerNumber} максимальное количество очков в {maxScore}.");
        }
    }
}
