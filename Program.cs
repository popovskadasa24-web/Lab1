using System;
using System.Text;

namespace TestStatsApp
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Початковий масив балів (0–100), заповнений наперед
            int[] scores = { 88, 95, 72, 60, 45, 91, 78 };

            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("\n=== СТАТИСТИКА РЕЗУЛЬТАТІВ ТЕСТУВАННЯ (ВАРІАНТ 1) ===");
                Console.WriteLine("1. Вихід");
                Console.WriteLine("2. Додати результат");
                Console.WriteLine("3. Показати всі результати");
                Console.WriteLine("4. Показати середній бал");
                Console.WriteLine("5. Показати найвищий і найнижчий бал");
                Console.WriteLine("6. Показати розподіл за категоріями");

                int choice = ReadInt("Оберіть пункт (1–6): ", 1, 6);

                isRunning = choice switch
                {
                    1 => HandleExit(),
                    2 => HandleAddScore(ref scores),
                    3 => HandleShowAll(scores),
                    4 => HandleShowAverage(scores),
                    5 => HandleShowMinMax(scores),
                    6 => HandleShowDistribution(scores),
                    _ => true
                };
            }
        }

        static bool HandleExit()
        {
            Console.WriteLine("Роботу завершено.");
            return false;
        }

        static bool HandleAddScore(ref int[] scores)
        {
            int newScore = ReadInt("Введіть бал (0–100): ", 0, 100);
            Array.Resize(ref scores, scores.Length + 1);
            scores[^1] = newScore;
            Console.WriteLine($"Результат {newScore} додано (усього записів: {scores.Length}).");
            return true;
        }

        static bool HandleShowAll(int[] scores)
        {
            if (scores.Length == 0)
            {
                Console.WriteLine("Немає даних.");
                return true;
            }

            Console.WriteLine("\n--- Усі результати тестування ---");
            for (int i = 0; i < scores.Length; i++)
            {
                Console.WriteLine($"[{i}] {scores[i]} ({ClassifyScore(scores[i])})");
            }
            return true;
        }

        static bool HandleShowAverage(int[] scores)
        {
            if (scores.Length == 0)
            {
                Console.WriteLine("Немає даних.");
                return true;
            }

            double avg = CalculateAverage(scores);
            Console.WriteLine($"Середній бал: {avg:F2}");
            return true;
        }

        static bool HandleShowMinMax(int[] scores)
        {
            if (scores.Length == 0)
            {
                Console.WriteLine("Немає даних.");
                return true;
            }

            int maxIdx = FindMaxIndex(scores);
            int minIdx = FindMinIndex(scores);

            Console.WriteLine($"Найвищий бал: {scores[maxIdx]} (позиція {maxIdx})");
            Console.WriteLine($"Найнижчий бал: {scores[minIdx]} (позиція {minIdx})");
            return true;
        }

        static bool HandleShowDistribution(int[] scores)
        {
            if (scores.Length == 0)
            {
                Console.WriteLine("Немає даних.");
                return true;
            }

            int excellent = 0, good = 0, satisfactory = 0, poor = 0;
            foreach (int score in scores)
            {
                switch (ClassifyScore(score))
                {
                    case "відмінно": excellent++; break;
                    case "добре": good++; break;
                    case "задовільно": satisfactory++; break;
                    default: poor++; break;
                }
            }

            Console.WriteLine("\n--- Розподіл за категоріями ---");
            Console.WriteLine($"відмінно (90+):     {excellent}");
            Console.WriteLine($"добре (75–89):       {good}");
            Console.WriteLine($"задовільно (60–74):  {satisfactory}");
            Console.WriteLine($"незадовільно (<60):  {poor}");
            return true;
        }

        static double CalculateAverage(int[] values)
        {
            if (values.Length == 0) return 0;

            int sum = 0;
            foreach (int v in values) sum += v;
            return (double)sum / values.Length;
        }

        static int FindMaxIndex(int[] values)
        {
            int maxIndex = 0;
            for (int i = 1; i < values.Length; i++)
            {
                if (values[i] > values[maxIndex]) maxIndex = i;
            }
            return maxIndex;
        }

        static int FindMinIndex(int[] values)
        {
            int minIndex = 0;
            for (int i = 1; i < values.Length; i++)
            {
                if (values[i] < values[minIndex]) minIndex = i;
            }
            return minIndex;
        }

        static string ClassifyScore(int score) => score switch
        {
            >= 90 => "відмінно",
            >= 75 => "добре",
            >= 60 => "задовільно",
            _ => "незадовільно"
        };

        static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Некоректне значення. Введіть ціле число від {min} до {max}.");
            }
        }
    }
}
