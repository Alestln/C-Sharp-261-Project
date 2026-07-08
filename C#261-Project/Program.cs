using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C_261_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // int number = 5;

            // Целочисленное деление
            // При целочисленном делении у результата отбрасывается дробная часть, и результатом является целое число.
            // Console.WriteLine(number / 2);

            // Деление с плавающей точкой
            // При делении с плавающей точкой результат сохраняет дробную часть, и результатом является число с плавающей точкой.
            // Console.WriteLine((double)number / 2);

            // Задача 1
            // Написать программу, которая будет выводить таблицу умножения для числа, введенного пользователем.

            /*int number;

            do
            {
                Console.Write("Введите положительное число для вывода таблицы умножения: ");
                number = int.Parse(Console.ReadLine());

                if (number < 1)
                {
                    Console.WriteLine("Ошибка! Введите положительное число.");
                }
            }
            while (number < 1);

            Console.WriteLine($"Таблица умножения для {number}:");

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{number} * {i} = {number * i}");
            }*/

            // Задача 2
            int number;
            do
            {
                Console.Write("Введите целое положительное число: ");
                number = int.Parse(Console.ReadLine());

                if (number < 1)
                {
                    Console.WriteLine("Ошибка! Введите положительное число.");
                }
            }
            while (number < 1);

            int countDigits = 0;
            int maxDigit = number % 10;

            /*while (number != 0)
            {
                int digit = number % 10; // Получаем последнюю цифру числа
                Console.WriteLine(digit);

                countDigits++;

                if (digit > maxDigit)
                {
                    maxDigit = digit;
                }

                number /= 10; // Убираем последнюю цифру из числа
            }*/

            for (int i = number; i != 0; i /= 10)
            {
                int digit = i % 10; // Получаем последнюю цифру числа
                Console.WriteLine(digit);

                countDigits++;

                if (digit > maxDigit)
                {
                    maxDigit = digit;
                }
            }

            Console.WriteLine($"Максимальная цифра в числе: {maxDigit}");
            Console.WriteLine($"Количество цифр в числе: {countDigits}");
            Console.WriteLine($"Число введенное пользователем: {number}");
        }
    }
}
