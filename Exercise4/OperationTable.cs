using System;
using System.Collections.Generic;

namespace Exercise4
{

    public class OperationTable<T>
    {
        // הגדרת "נציג" - תבנית לפונקציה שמקבלת שני ערכים ומחזירה תוצאה
        public delegate T OpFunc(T x, T y);

        private List<T> _rowValues;
        private List<T> _colValues;
        private OpFunc _op;

        //בנאי (Constructor) - מקבל את הנתונים ושומר אותם
        public OperationTable(List<T> rowValues, List<T> colValues, OpFunc op)
        {
            _rowValues = rowValues;
            _colValues = colValues;
            _op = op;
        }

        // פונקציה המדפיסה את הטבלה
        public void Print()
        {
            foreach (var rowVal in _rowValues)
            {
                foreach (var colVal in _colValues)
                {
                    // חישוב הערך והדפסתו
                    T result = _op(rowVal, colVal);
                    Console.Write($"{result}\t");
                }
                Console.WriteLine();
            }
        }
    }
}