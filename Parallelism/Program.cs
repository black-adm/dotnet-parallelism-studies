using System.Diagnostics;

class Program
{
    static void Main()
    {
        var sw = new Stopwatch();
        sw.Start();
        
        var result = PrimesInRangeThreadNoLock(200, 800000);
        sw.Stop();

        var millisecond = sw.ElapsedMilliseconds / 1000;
        var processors = Environment.ProcessorCount;
        
        Console.WriteLine($"{result} prime numbers found in {millisecond} seconds ({processors} processors).");
    }

    public static long PrimesInRangeSlow(long start, long end)
    {
        long result = 0;
        
        for (var number = start; number < end; number++)
            if (IsPrime(number)) result++;

        return result;
    }

    public static long PrimesInRangeThreadLock(long start, long end)
    {
        long result = 0;
        var lockObject = new object();
        var range = end - start;
        var numberOfThreads = (long)Environment.ProcessorCount;
        var threads = new Thread[numberOfThreads];
        var chunkSize = range / numberOfThreads;

        for (long i = 0; i < numberOfThreads; i++)
        {
            var chunkStart = start + i * chunkSize;
            var chunkEnd = (i == (numberOfThreads - 1)) ? end : chunkStart + chunkSize;

            threads[i] = new Thread(() =>
            {
                for (var number = chunkStart; number < chunkEnd; number++)
                    if (IsPrime(number))
                        lock (lockObject) result++;
            });
            
            threads[i].Start();
        }

        foreach (var thread in threads)
            thread.Join();

        return result;
    }

    public static long PrimesInRangeThreadNoLock(long start, long end)
    {
        var range = end - start;
        var numberOfThreads = (long)Environment.ProcessorCount;
        var threads = new Thread[numberOfThreads];
        var results = new long[numberOfThreads];
        var chunkSize = range / numberOfThreads;

        for (long i = 0; i < numberOfThreads; i++)
        {
            var chunkStart = start + i * chunkSize;
            var chunkEnd = i == (numberOfThreads - 1) ? end : chunkStart + chunkSize;
            var current = i;

            threads[i] = new Thread(() =>
            {
                results[current] = 0;

                for (var number = chunkStart; number < chunkEnd; number++)
                    if (IsPrime(number)) results[current]++;
            });
            
            threads[i].Start();
        }
        
        foreach (var thread in threads)
            thread.Join();

        return results.Sum();
    }
    
    static bool IsPrime(long number)
    {
        if (number == 2) 
            return true;
        
        if (number % 2 == 0) 
            return false;

        for (long divisor = 3; divisor < (number / 2); divisor += 2)
            if (number % divisor == 0) return false;
        
        return true;
    }
}