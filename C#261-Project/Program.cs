namespace C_261_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 2...5
            // [2, 2, 3, 5, 4]

            // Оценку 2 получило 2 студента
            // Оценку 3 получил 1 студент
            // Оценку 4 получил 1 студент
            // Оценку 5 получил 1 студент

            const int minGrade = 60;
            const int maxGrade = 100;
            const int studentCount = 5;

            int[] grades = new int[studentCount];

            for (int i = 0; i < grades.Length; i++)
            {
                grades[i] = Random.Shared.Next(minGrade, maxGrade + 1);
            }

            for (int i = 0; i < grades.Length; i++)
            {
                Console.WriteLine($"Student {i + 1} received grade: {grades[i]}");
            }

            int[] counts = new int[maxGrade + 1];
            for (int i = 0; i < grades.Length; i++)
            {
                counts[grades[i]]++;
            }

            Console.WriteLine();

            for (int i = minGrade; i < counts.Length; i++)
            {
                Console.WriteLine($"Оценку {i} получило {counts[i]} студентов");
            }
        }
    }
}
