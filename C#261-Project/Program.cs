namespace C_261_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Генерация случайного числа от 1 до 100
            Random.Shared.Next(1, 100);

            // Тернарный оператор
            /*int number = 10;
            string text = number > 0 ? "Number is greater than 0" : "Number is not greater than 0";

            string text2;
            if (number > 0)
            {
                text2 = "Number is greater than 0";
            }
            else
            {
                text2 = "Number is not greater than 0";
            }*/

            // TryParse
            // Console.Write("Enter a number: ");
            // int number = int.Parse(Console.ReadLine()); // Исключение, если введено не число

            // bool isParsed = int.TryParse(Console.ReadLine(), out int result);

            /*if (!int.TryParse(Console.ReadLine(), out int result))
            {
                Console.WriteLine("Не получилось!");
                return;
            }*/

            // Синтаксис цикла while
            /*while (условие)
            {
                тело_цикла
            }*/

            /*int number = 11;
            while (number <= 10)
            {
                Console.WriteLine(number);
                number++;
            }*/

            // Бесконечный цикл
            /*while (true)
            {

            }*/

            // Синтаксис цикла do while
            /*do
            {
                тело_цикла
            }
            while (условие);*/

            /*int number = 11;
            do
            {
                Console.WriteLine(number);
                number++;
            } while (number <= 10);*/

            // Пример ввода пользователя

            /*bool isParsed;
            int number;
            do
            {
                Console.Write("Enter a number from 1 to 100: ");
                string input = Console.ReadLine();
                isParsed = int.TryParse(input, out number);
            }
            while (!isParsed || number < 1 || number > 100);*/

            /*int number;
            while (true)
            {
                Console.Write("Enter a number from 1 to 100: ");

                if (!int.TryParse(Console.ReadLine(), out number))
                {
                    Console.WriteLine("Invalid input.");
                    continue;
                }

                if (number < 1 || number > 100)
                {
                    Console.WriteLine("Number is not within the valid range.");
                    continue;
                }

                break;
            }

            Console.WriteLine($"You entered the number: {number}");*/

            // Бесконечный цикл do while
            /*do
            {
                
            }
            while (true);*/

            // Синтаксис цикла for
            /*for (создание переменной счетсчика; условие цикла; шаг счетсчика)
            {
                тело цикла
            }*/

            /*for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
            }*/

            // Бесконечный цикл for
            /*for (; ;)
            {
                
            }*/
        }
    }
}
