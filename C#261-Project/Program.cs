namespace C_261_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Log("My message");
            // Test(2.2, 12); // От порядка параметров зависит вызов определенного метода

            // RecursiveMethod();

            /*bool result = Divide(1, 2, out double number);
            Console.WriteLine(result);
            Console.WriteLine(number);*/

            /*int number = 5;
            Console.WriteLine($"Число до вызова метода = {number}");
            ChangeValueType(number); // Значения значимых типов копируются в параметр метода
            Console.WriteLine($"Число после вызова метода = {number}");*/

            /*int[] array = { 1, 2, 3 };
            Console.WriteLine($"Первый элемент массива до вызова метода = {array[0]}");
            ChangeRefType(array);
            Console.WriteLine($"Первый элемент массива после вызова метода = {array[0]}");*/

            int number = 5;
            Console.WriteLine($"Число до вызова метода = {number}");
            ChangeValueType(ref number);
            Console.WriteLine($"Число после вызова метода = {number}");
        }

        static void ChangeRefType(int[] array)
        {
            array[0] = 42;
        }

        static void ChangeValueType(int number)
        {
            number = 42;
        }

        static void ChangeValueType(ref int number)
        {
            number = 11;
        }

        // Сигнатура метода - это идентификация любого метода,
        // которая состоит из названия метода, количества параметров метода и порядком параметров.
        static void Log()
        {
            Console.WriteLine($"[{DateTime.UtcNow}] [{nameof(Program)}] Message: base log.");
        }

        static void Log(string message)
        {
            Console.WriteLine($"[{DateTime.UtcNow}] [{nameof(Program)}] Message: {message}");
        }

        static void Test(int a, double b)
        {
            Console.WriteLine("Test1");
        }

        static void Test(double a, int b)
        {
            Console.WriteLine("Test2");
        }

        static void RecursiveMethod()
        {
            Console.WriteLine("Я рекурсивный метод");

            int number = Random.Shared.Next(1, 100);
            Console.WriteLine(number);
            if (number > 50)
            {
                return;
            }

            RecursiveMethod();
        }

        static bool Divide(int left, int right, out double result)
        {
            if (right == 0)
            {
                result = 0;
                return false;
            }

            result = left / (double)right;
            return true;
        }
    }
}
