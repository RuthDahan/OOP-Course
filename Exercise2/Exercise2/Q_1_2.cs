using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise2
{
    internal class Q_1_2
    {
        public void RunQuestion1()
        {
            // הקוד של שאלה 1
            long arraySize = 10_000;
            while (true)
            {
                try
                {
                    Console.WriteLine($"Allocating array of size {arraySize:N0}");
                    long[] largeArray = new long[arraySize];
                    arraySize *= 10;
                }
                catch (OutOfMemoryException)
                {
                    Console.WriteLine("Caught OutOfMemoryException");
                    break;
                }
            }
        }

        public void RunQuestion2()
        {
            // הקוד של שאלה 2
            long array_size = 1_000_000_000;
            long[] a = new long[array_size];
            long[] a = new long[array_size];
            Random rand = new Random();
            long iterations = 10_000_000;

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            long index = 200_000_000;
            for (long i = 0; i < iterations; i++)
            {
                int value = rand.Next(1000);
                a[index] = value;
                index = (index + 1) % array_size;
            }
            stopwatch.Stop();

            Console.WriteLine($"Time taken for sequential access: {stopwatch.ElapsedMilliseconds} ms");

            stopwatch.Start();
            index = 0;
            for (long i = 0; i < iterations; i++)
            {
                int value = rand.Next(1000);
                a[index] = value;
                if (i % 99_000 == 0)
                {
                    Console.WriteLine($"Iteration: {i}: index {index:N0}");
                }
                index = (index + 1300) % array_size;
            }
            stopwatch.Stop();

            Console.WriteLine($"Time taken for random access: {stopwatch.ElapsedMilliseconds} ms");
        }
    }
}

