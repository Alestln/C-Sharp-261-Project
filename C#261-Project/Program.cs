namespace C_261_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Пример анкеты
            /*Console.Write("Введите ваше имя: ");
            string name = Console.ReadLine();
            // int age = Console.ReadLine(); // Ошибка: Console.ReadLine() возвращает строку, а не число.
            // 1 способ: Convert.ToInt32()
            // int age = Convert.ToInt32(Console.ReadLine());
            // 2 способ: int.Parse()
            Console.Write("Введите ваш возраст: ");
            int age = int.Parse(Console.ReadLine());

            // Имя пользователя: Alex

            // 1 способ: Конкатенация строк
            // Console.WriteLine("Имя пользователя: " + name);

            // 2 способ: Форматирование строк
            // Console.WriteLine("Имя пользователя: {0}\nВозраст: {1}", name, 25);

            // 3 способ: Интерполяция строк
            Console.WriteLine($"Имя пользователя: {name}");
            Console.WriteLine($"Возраст: {age}");*/

            // Примеры работы с операторами

            Console.Write("Введите первое число: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Введите второе число: ");
            int b = int.Parse(Console.ReadLine());

            int sum = a + b;

            Console.WriteLine($"Сумма: {sum}");
            Console.WriteLine($"Разность: {a - b}");
            Console.WriteLine($"Произведение: {a * b}");
            Console.WriteLine($"Остаток: {a % b}");
            Console.WriteLine($"Частное: {(double)a / b}");

            double result = ((double)a + b * 2) / (-b + 30) * (-b * a + 3);
            Console.WriteLine(result);

            // int / int = int
            // double / int = double
            // int / double = double
            // double / double = double

            // Приведение типов
            // Безопасное приведение типов (неявное)
            /*byte c = 10;
            short d = c;*/ // неявное приведение типов (byte -> short)

            // Явное приведение типов (небезопасное)
            /*short c = -2;
            byte d = (byte)c;*/ // явное приведение типов (short -> byte)

        }
    }
}
