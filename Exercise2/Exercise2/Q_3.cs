using System;

namespace Exercise2
{
    internal class Q_3
    {
        // פונקציה שמחליפה שני פריטים במערך לפי אינדקסים
        public static void SwapArray(int[] arr, int i, int j)
        {
            int temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
        }

        // פונקציה גנרית שמחליפה בין שני משתנים מהסוג T
        public static void SwapVariables<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        // הפונקציה הראשית של תרגיל 3
        public static void Run()
        {
            Console.WriteLine("תרגיל 3 - Swap");

            int[] array = { 1, 2, 3, 4, 5 };
            Console.WriteLine("מערך לפני החלפה: " + string.Join(", ", array));

            // דוגמה להחלפה במערך
            SwapArray(array, 1, 3); // מחליף בין התאים 1 ו-3
            Console.WriteLine("מערך אחרי SwapArray: " + string.Join(", ", array));

            // דוגמה להחלפה בין משתנים
            int x = 10, y = 20;
            Console.WriteLine($"לפני SwapVariables: x={x}, y={y}");
            SwapVariables(ref x, ref y);
            Console.WriteLine($"אחרי SwapVariables: x={x}, y={y}");

            // בדיקה אם אפשר להשתמש ב-SwapVariables על פריטים במערך
            SwapVariables(ref array[0], ref array[4]);
            Console.WriteLine("מערך אחרי SwapVariables על פריטים במערך: " + string.Join(", ", array));
        }
    }
}
