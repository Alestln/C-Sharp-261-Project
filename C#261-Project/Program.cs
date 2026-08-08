namespace C_261_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ПРОТОТИП
            // Реализовать консольную игру "Угадай пару"

            /*char[] cardSymbols = [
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
            }*/

            char[] cardSymbols = [
                '+', '-', '*', '/', '=', '%', '&', '#'
            ];

            (char Symbol, bool Reveal)[,] cards = CreateField(cardSymbols);
            // bool[,] revealed = new bool[cards.GetLength(0), cards.GetLength(1)];

            cards[1, 1].Reveal = true;

            PrintField(cards);

            // Кортеж
            /*(int Number, char Symbol) name = (1, '+');
            Console.WriteLine(name.Number);
            Console.WriteLine(name.Symbol);*/

            // Пример массива кортежей
            /*(int row, int col)[] values = new (int, int)[2]
            {
                (0, 0),
                (1, 1)
            };*/
        }

        static (char Symbol, bool Reveal)[,] CreateField(char[] cardSymbols)
        {
            int rows, cols;

            do
            {
                rows = Random.Shared.Next(2, cardSymbols.Length * 2);
                cols = Random.Shared.Next(2, cardSymbols.Length * 2);
            }
            while ((rows * cols) % 2 != 0 || (rows * cols) > cardSymbols.Length * 2);

            (char Symbol, bool Reveal)[,] cards = new (char Symbol, bool Reveal)[rows, cols];

            Init(cards, cardSymbols);

            return cards;
        }

        static void Init((char Symbol, bool Reveal)[,] cards, char[] cardSymbols)
        {
            int index = 0;
            for (int i = 0; i < cards.GetLength(0); i++)
            {
                for (int j = 0; j < cards.GetLength(1); j++)
                {
                    cards[i, j].Symbol = cardSymbols[index / 2];
                    index++;
                }
            }

            Shuffle(cards);
        }

        static void Shuffle((char Symbol, bool Reveal)[,] cards)
        {
            for (int i = 0; i < cards.Length; i++)
            {
                int row1 = Random.Shared.Next(0, cards.GetLength(0));
                int col1 = Random.Shared.Next(0, cards.GetLength(1));

                int row2 = Random.Shared.Next(0, cards.GetLength(0));
                int col2 = Random.Shared.Next(0, cards.GetLength(1));

                (char Symbol, bool Reveal) temp = cards[row1, col1];
                cards[row1, col1] = cards[row2, col2];
                cards[row2, col2] = temp;

                // Краткая запись для обмена значениями в C# 7.0 и выше
                // (cards[row1, col1], cards[row2, col2]) = (cards[row2, col2], cards[row1, col1]);
            }
        }

        static void PrintField((char Symbol, bool Reveal)[,] cards)
        {
            const char unknownCardSymbol = '?';

            for (int i = 0; i < cards.GetLength(0); i++)
            {
                for (int j = 0; j < cards.GetLength(1); j++)
                {
                    if (cards[i, j].Reveal)
                    {
                        Console.Write($"{cards[i, j].Symbol}\t");
                    }
                    else
                    {
                        Console.Write($"{unknownCardSymbol}\t");
                    }
                }
                Console.WriteLine();
            }
        }
    }
}
