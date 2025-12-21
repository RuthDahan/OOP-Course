using System;

namespace Exercise3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //---Question 1
            Q1.Run();

            // --- Question 4
            double[] data = { 10.5, 20.0, 5.5, 40.2, 15.8 }; // Sample data
            /*
            //Random Array
            Random rand = new Random();
            double[] data = new double[10];
            for (int i = 0; i < data.Length; i++)
            {
                data[i] = rand.NextDouble() * 100;
            }*/
            SumCalculator sumCalc = new SumCalculator();
            MaxCalculator maxCalc = new MaxCalculator();

            // Sending methods as delegates
            ArrayProcessor.ProcessArray(data, sumCalc.AddToSum);
            ArrayProcessor.ProcessArray(data, maxCalc.UpdateMax);

            Console.WriteLine("--- Results using Classes (Q4) ---");
            Console.WriteLine($"Total Sum: {sumCalc.Sum}");
            Console.WriteLine($"Max Value: {maxCalc.Max}");

            // --- Question 5
            double lambdaSum = 0;
            double lambdaMax = double.MinValue;

            // Lambda for sum
            ArrayProcessor.ProcessArray(data, (val) => lambdaSum += val);

            // Lambda for max
            ArrayProcessor.ProcessArray(data, (val) => {
                if (val > lambdaMax) lambdaMax = val;
            });

            Console.WriteLine("\n--- Results using Lambdas (Q5) ---");
            Console.WriteLine($"Lambda Sum: {lambdaSum}");
            Console.WriteLine($"Lambda Max: {lambdaMax}");



            // --- Question 6
            Console.WriteLine("\n--- Multiplication Table (1-10) ---");
            OperationTable table = new OperationTable(1, 10, 1, 10, (x, y) => x * y);
            table.Print();

            Console.WriteLine("\n--- Addition Table (1-5) ---");
            OperationTable addTable = new OperationTable(1, 5, 1, 5, (x, y) => x + y);
            addTable.Print();


            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

    }
}



























/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            //Q1.Run();




            
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
*/