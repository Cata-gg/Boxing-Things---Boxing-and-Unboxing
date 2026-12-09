
using System;
using System.Diagnostics;

class Program
{
    const int N = 10_000_000;
    const int Repetitions = 5;

    static int[] numbers = new int[N];
    static object[] objects = new object[N];
    static long sink;

    static void Main()
    {
        // Initializarea datelor
        for (int i = 0; i < N; i++)
            numbers[i] = i;

        Console.WriteLine($"Test cu {N:N0} de valori");
        Console.WriteLine($"Repetari: {Repetitions}\n");

        // Incalzirea metodelor
        WithoutBoxing();
        Boxing();
        Unboxing();

        // Masurarea testelor
        double t1 = Measure("Fara boxing", WithoutBoxing);
        double t2 = Measure("Boxing", Boxing);
        double t3 = Measure("Unboxing", Unboxing);

        // Compararea rezultatelor
        Console.WriteLine("\nCOMPARATIE");
        Console.WriteLine("---------------------------");

        Console.WriteLine($"Boxing: {t2 / t1:F2} ori fata de fara boxing");
        Console.WriteLine($"Unboxing: {t3 / t1:F2} ori fata de fara boxing");

        Console.WriteLine("\nChecksum: " + sink);
    }

    // Fara boxing
    static void WithoutBoxing()
    {
        long sum = 0;

        for (int i = 0; i < N; i++)
            sum += numbers[i];

        sink += sum;
    }

    // Boxing: int -> object
    static void Boxing()
    {
        for (int i = 0; i < N; i++)
            objects[i] = numbers[i];
    }

    // Unboxing: object -> int
    static void Unboxing()
    {
        long sum = 0;

        for (int i = 0; i < N; i++)
            sum += (int)objects[i];

        sink += sum;
    }

    // Masurarea timpului, memoriei si colectarilor GC
    static double Measure(string name, Action test)
    {
        double totalTime = 0;
        long totalMemory = 0;
        int totalGC = 0;

        for (int i = 0; i < Repetitions; i++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            long memoryBefore = GC.GetAllocatedBytesForCurrentThread();

            int gcBefore =
                GC.CollectionCount(0) +
                GC.CollectionCount(1) +
                GC.CollectionCount(2);

            Stopwatch sw = Stopwatch.StartNew();

            test();

            sw.Stop();

            totalTime += sw.Elapsed.TotalMilliseconds;

            totalMemory +=
                GC.GetAllocatedBytesForCurrentThread() - memoryBefore;

            int gcAfter =
                GC.CollectionCount(0) +
                GC.CollectionCount(1) +
                GC.CollectionCount(2);

            totalGC += gcAfter - gcBefore;
        }

        double averageTime = totalTime / Repetitions;
        double averageMemory = totalMemory / Repetitions / (1024.0 * 1024.0);

        Console.WriteLine($"\n{name}");
        Console.WriteLine($"Timp mediu: {averageTime:F2} ms");
        Console.WriteLine($"Memorie alocata: {averageMemory:F2} MB");
        Console.WriteLine($"Colectari GC: {totalGC}");

        return averageTime;
    }
}
