namespace C_261_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ПРОТОТИП
            // Реализовать консольную игру "Угадай пару"

            char[] cardSymbols = [
                '+', '-', '*', '/', '=', '%', '&', '#'
            ];

            // 1. Количество карт должно быть четным
            // 2. Количество карт не должно превышать количество пар символов, которые мы можем использовать для карт
            const int rows = 4;
            const int cols = 4;

            char[,] cards = new char[rows, cols];

            int index = 0;
            for (int i = 0; i < cards.GetLength(0); i++)
            {
                for (int j = 0; j < cards.GetLength(1); j++)
                {
                    cards[i, j] = cardSymbols[index / 2];
                    index++;
                }
            }

            for (int i = 0; i < cards.Length; i++)
            {
                int row1 = Random.Shared.Next(0, cards.GetLength(0));
                int col1 = Random.Shared.Next(0, cards.GetLength(1));

                int row2 = Random.Shared.Next(0, cards.GetLength(0));
                int col2 = Random.Shared.Next(0, cards.GetLength(1));

                char temp = cards[row1, col1];
                cards[row1, col1] = cards[row2, col2];
                cards[row2, col2] = temp;

                // Краткая запись для обмена значениями в C# 7.0 и выше
                // (cards[row1, col1], cards[row2, col2]) = (cards[row2, col2], cards[row1, col1]);
            }

            for (int i = 0; i < cards.GetLength(0); i++)
            {
                for (int j = 0; j < cards.GetLength(1); j++)
                {
                    Console.Write($"{cards[i, j]}\t");
                }
                Console.WriteLine();
            }


        }
    }
}
