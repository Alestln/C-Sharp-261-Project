namespace C_261_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*MethodName();

            CookSandwich();*/

            /*int speed = 60;
            Drive(speed);

            // переключили передачу
            speed = 200;
            Drive(speed);*/

            /*double[] randomNumbers = new double[10];

            for (int i = 0; i < randomNumbers.Length; i++)
            {
                randomNumbers[i] = RandomDouble();
            }

            Console.WriteLine("Случайные дробные числа:");
            for (int i = 0; i < randomNumbers.Length; i++)
            {
                Console.WriteLine($"Число №{i + 1}: {randomNumbers[i]}");
            }*/

            /*int number = 1;
            MethodValueTypeTest(number);
            Console.WriteLine(number);*/

            int[] numbers = { 1, 2, 3 };
            MethodRefTypeTest(numbers);
            Console.WriteLine(numbers[0]);
        }

        /*static void MethodName()
        {
            Console.WriteLine("I am method!!!");
        }

        static void CookSandwich()
        {
            Console.WriteLine("Нарезаем хлеб");
            Console.WriteLine("Мажет на хлеб масло");
            Console.WriteLine("Нарезаем колбасу");
            Console.WriteLine("Ложим колбасу на масло");
        }*/

        /*static void Drive(int speed)
        {
            Console.WriteLine($"Автомобиль едет со скоростью {speed} км/ч");
        }*/

        /*static double RandomDouble()
        {
            int integerPart = Random.Shared.Next(); // 42
            int doublePart = Random.Shared.Next(); // 2 -> 0.2

            int count = 0;
            for (int i = doublePart; i != 0; i /= 10)
            {
                count++;
            }

            // doublePart / (10 ^ count)
            double randomNumber = integerPart + (doublePart / Math.Pow(10, count));
            return randomNumber; // 42.2
        }*/

        /*static void MethodValueTypeTest(int number)
        {
            number = 42;
        }*/

        static void MethodRefTypeTest(int[] numbers)
        {
            numbers[0] = 42;
        }
    }
}
