using System;
using System.Diagnostics;
using System.Threading;

namespace Exercise2
{
    internal class Q_4
    {
        // כאן מגדירים את המערך והגודל שלו
        static long[] array;
        static int arraySize = 10_000_000;

        // פונקציה שממלאת חלק מהמערך במספרים אקראיים
        static void WriteArray(int start, int end)
        {
            Random rand = new Random();
            for (int i = start; i < end; i++)
            {
                array[i] = rand.Next(1000);
            }
        }

        // הפונקציה הראשית של התרגיל
        public static void Run()
        {
            array = new long[arraySize];

            // מצב א: שני threads על אזורים שונים
            Thread t1 = new Thread(() => WriteArray(0, arraySize / 2));
            Thread t2 = new Thread(() => WriteArray(arraySize / 2, arraySize));

            Stopwatch sw = new Stopwatch();
            sw.Start();
            t1.Start();
            t2.Start();
            t1.Join();
            t2.Join();
            sw.Stop();
            Console.WriteLine("זמן כאשר תהליכונים על אזורים שונים: " + sw.ElapsedMilliseconds + " ms");

            // מצב ב: שני threads על כל המערך
            t1 = new Thread(() => WriteArray(0, arraySize));
            t2 = new Thread(() => WriteArray(0, arraySize));

            sw.Restart();
            t1.Start();
            t2.Start();
            t1.Join();
            t2.Join();
            sw.Stop();
            Console.WriteLine("זמן כאשר תהליכונים על כל המערך: " + sw.ElapsedMilliseconds + " ms");
        }
    }
}
