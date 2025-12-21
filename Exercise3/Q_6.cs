using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise3
{
    public class OperationTable
    {   
        public delegate int OpFunc(int x, int y);

        private int startRow, endRow, startCol, endCol;
        private OpFunc op;

        // Constructor to set up the table boundaries and the operation
        public OperationTable(int startRow, int endRow, int startCol, int endCol, OpFunc op)
        {
            this.startRow = startRow;
            this.endRow = endRow;
            this.startCol = startCol;
            this.endCol = endCol;
            this.op = op;
        }

        // Method to print the calculated table
        public void Print()
        {
            for (int i = startRow; i <= endRow; i++)
            {
                for (int j = startCol; j <= endCol; j++)
                {
                    // Call the delegate and print result with a tab space
                    Console.Write(op(i, j) + "\t");
                }
                // Move to next line after finishing a row
                Console.WriteLine();
            }
        }
    }
}