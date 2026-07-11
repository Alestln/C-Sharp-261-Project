namespace C_261_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*string user1 = "Вася";
            string user2 = "Петя";
            string user3 = "Маша";
            string user4 = "Витя";
            string user5 = "Саша";

            int count = 0;
            if (user1[0] == 'В')
            {
                count++;
            }
            if (user2[0] == 'В')
            {
                count++;
            }
            if (user3[0] == 'В')
            {
                count++;
            }
            if (user4[0] == 'В')
            {
                count++;
            }
            if (user5[0] == 'В')
            {
                count++;
            }

            Console.WriteLine(user1);
            Console.WriteLine(user2);
            Console.WriteLine(user3);
            Console.WriteLine(user4);
            Console.WriteLine(user5);
            Console.WriteLine($"Count of users whose names start with 'В': {count}");*/

            string[] users = { "Вася", "Петя", "Маша", "Витя", "Саша" };

            int count = 0;
            for (int i = 0; i < users.Length; i++)
            {
                if (users[i][0] == 'В')
                {
                    count++;
                }
            }

            Console.WriteLine($"Count of users whose names start with 'В': {count}");

            // Создание массивов
            // 1 способ
            //int[] numbers; // Объявление массива, но не выделение памяти. Это не инициализированный массив.
            // 2 способ
            // int[] numbers = new int[5]; // Объявление и выделение памяти для массива из 5 элементов. Инициализированный массив.
            // 3 способ
            // int[] numbers = { 5, 3, 2, 11, 4 }; // Объявление и инициализация массива с конкретными значениями. Инициализированный массив.
            //                0, 1, 2,  3, 4 - индексы элементов массива

            // Надо поменять последний элемент массива на 15 и вывести его на экран.
            /*numbers[numbers.Length - 1] = 15;
            Console.WriteLine(numbers[numbers.Length - 1]);
            Console.WriteLine($"Length of the array: {numbers.Length}");*/

            // Console.WriteLine(numbers[5]); // Попытка доступа к элементу массива по индексу, который выходит за пределы массива. Это вызовет исключение IndexOutOfRangeException.

            int size = 10;
            int[] numbers = new int[size];

            // Инициализация массива случайными числами от 1 до 20
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = Random.Shared.Next(1, 21);
                Console.Write($"{numbers[i]} ");
            }

            // Вывод элементов массива на экран
            Console.Write("Одномерный массив: ");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write($"{numbers[i]} ");
            }
        }
    }
}
