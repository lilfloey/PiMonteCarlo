using System;
using System.IO;
using System.Diagnostics;

class Program {
    static void Main() {
        long[] nValues = { 1000000, 10000000, 100000000, 1000000000, 10000000000, 100000000000 };
        string file = "pi_results.csv";
        
        File.WriteAllText(file, "N,pi_est,precision,time_sec,tpp\n");
        Random r = new Random();

        foreach (long n in nValues) {
            long count = 0;
            Stopwatch sw = Stopwatch.StartNew();

            for (long i = 0; i < n; i++) {
                double x = r.NextDouble();
                double y = r.NextDouble();
                if (x * x + y * y <= 1) count++;
            }

            sw.Stop();
            double pi = 4.0 * count / n;
            double diff = Math.Abs(pi - Math.PI);
            double sec = sw.Elapsed.TotalSeconds;

            string line = $"{n},{pi},{diff},{sec},{sec/n}\n";
            File.AppendAllText(file, line);
            
            Console.WriteLine($"N: {n:N0} | Pi: {pi:F6} | Time: {sec:F2}sec");
        }
    }
}