using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Fraction> fractionsList = new List<Fraction>();

            for (int i = 1; i <= 12; i++)
            {
                fractionsList.Add(new Fraction(i, 12));
            }

            // 2. יצירת הטבלה
            OperationTable<Fraction> table = new OperationTable<Fraction>(
                fractionsList,   // ערכי השורות
                fractionsList,   // ערכי העמודות
                (x, y) => x + y  // הפעולה לביצוע operator
            );

            // 3. הדפסה
            Console.WriteLine("Fraction Addition Table (1/12 to 12/12):");
            table.Print();

        }
    }
}
