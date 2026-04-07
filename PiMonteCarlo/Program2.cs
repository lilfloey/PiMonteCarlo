using System;
using System.IO;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static async Task Main()
    {
        // Параметри 
        long[] nValues = { 
            1_000_000, 
            10_000_000, 
            100_000_000, 
            1_000_000_000, 
            10_000_000_000, 
            100_000_000_000 
        };

        int[] mValues = { 1, 2, 4, 8, 16, 32, 64, 128 };

        // Створення папки та шляху до файлу
        string resultsDir = "results";
        if (!Directory.Exists(resultsDir)) Directory.CreateDirectory(resultsDir);
        string filePath = Path.Combine(resultsDir, "pi_monte_carlo_parallel_results.csv");

        using (StreamWriter sw = new StreamWriter(filePath))
        {
            sw.WriteLine("N/M," + string.Join(",", mValues));
            Console.WriteLine("Запуск обчислень...");

            foreach (long n in nValues)
            {
                Console.Write($"{n:N0} | ");
                List<string> rowResults = new List<string> { n.ToString() };

                foreach (int m in mValues)
                {
                    Stopwatch swTimer = Stopwatch.StartNew();
                    
                    double pi = await CalculatePiParallel(n, m);
                    
                    swTimer.Stop();
                    double seconds = swTimer.Elapsed.TotalSeconds;

                    rowResults.Add(seconds.ToString("F4").Replace(',', '.'));
                    Console.Write($"M{m}: {seconds:F2}s ");
                }

                // Запис рядка для поточного N
                sw.WriteLine(string.Join(",", rowResults));
                sw.Flush(); // Зберігаємо після кожного N
                Console.WriteLine("| Готово");
            }
        }

        Console.WriteLine($"\nОбчислення завершено. Результати збережено у: {filePath}");
    }

    static async Task<double> CalculatePiParallel(long totalPoints, int threadCount)
    {
        long pointsPerThread = totalPoints / threadCount;
        long remainder = totalPoints % threadCount;

        Task<long>[] tasks = new Task<long>[threadCount];

        for (int i = 0; i < threadCount; i++)
        {
            // Останній потік забирає залишок, якщо N не ділиться націло на M
            long batchSize = (i == threadCount - 1) ? pointsPerThread + remainder : pointsPerThread;

            tasks[i] = Task.Run(() =>
            {
                long insideCount = 0;
                // новий Random для кожного потоку для уникнення блокувань та коректності
                Random rand = new Random(Guid.NewGuid().GetHashCode());

                for (long j = 0; j < batchSize; j++)
                {
                    double x = rand.NextDouble();
                    double y = rand.NextDouble();
                    if (x * x + y * y <= 1.0)
                    {
                        insideCount++;
                    }
                }
                return insideCount;
            });
        }

        long[] results = await Task.WhenAll(tasks);
        long totalInside = results.Sum();

        return 4.0 * totalInside / totalPoints;
    }
}
