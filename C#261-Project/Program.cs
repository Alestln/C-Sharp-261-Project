namespace C_261_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Операторы сравнения
            // == - равно
            // != - не равно
            // > - больше
            // < - меньше
            // >= - больше или равно
            // <= - меньше или равно

            // int x = 6;
            /*bool isEqual = x == 5;*/

            /*if (условие)
            {
                тело_условия
            }*/

            /*if (x == 5)
            {
                Console.WriteLine("Equal");
            }
            else
            {
                Console.WriteLine("Not equal");
            }*/

            /*Console.Write("Введите порядковый номер пальца руки: ");
            int fingerNumber = Convert.ToInt32(Console.ReadLine());

            if (fingerNumber == 1)
            {
                Console.WriteLine("Большой палец");
            }
            else if (fingerNumber == 2)
            {
                Console.WriteLine("Указательный палец");
            }
            else if (fingerNumber == 3)
            {
                Console.WriteLine("Средний палец");
            }
            else if (fingerNumber == 4)
            {
                Console.WriteLine("Безымянный палец");
            }
            else if (fingerNumber == 5)
            {
                Console.WriteLine("Мизинец");
            }
            else
            {
                Console.WriteLine("Такого пальца нет");
            }*/

            // Логические операторы
            // && - логическое И
            // || - логическое ИЛИ
            // ! - логическое НЕ

            /*int x = 5;
            int y = 5;*/

            /*if (x == 5 && y == 5)
            {
                Console.WriteLine("Both x and y are 5");
            }*/

            // Расшифровка логического И (&&)
            /*if (x == 5)
            {
                if (y == 5)
                {
                    Console.WriteLine("Both x and y are 5");
                }
            }*/

            /*if (x < 0 || y < 0)
            {
                Console.WriteLine("At least one of x or y is negative");
            }*/

            // Расшифровка логического ИЛИ (||)
            /*if (x < 0)
            {
                Console.WriteLine("At least one of x or y is negative");
            }

            if (y < 0)
            {
                Console.WriteLine("At least one of x or y is negative");
            }*/

            /*switch (рассматриваемое_значение)
            {
                case значение_1:
                    // действия для значения 1
                    break; // Это выход из блока switch, если рассматриваемое_значение совпадает с значение_1
                case значение_2:
                    // действия для значения 2
                    break;
                default:
                    // действия по умолчанию
                    break;
            }*/

            Console.Write("Введите порядковый номер пальца руки: ");
            int fingerNumber = Convert.ToInt32(Console.ReadLine());

            switch (fingerNumber)
            {
                case 1:
                    Console.WriteLine("Большой палец");
                    break;
                case 2:
                    Console.WriteLine("Указательный палец");
                    break;
                case 3:
                    Console.WriteLine("Средний палец");
                    break;
                case 4:
                    Console.WriteLine("Безымянный палец");
                    break;
                case 5:
                    Console.WriteLine("Мизинец");
                    break;
                default:
                    Console.WriteLine("Такого пальца нет");
                    break;
            }

            Console.WriteLine("End of program");
        }
    }
}
