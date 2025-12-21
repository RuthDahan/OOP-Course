using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Exercise3
{
    public class SumCalculator
    {
        public double Sum { get; private set; } = 0;

        public void AddToSum(double val)
        {
            Sum += val;
        }
    }

    public class MaxCalculator
    {
        public double Max { get; private set; } = double.MinValue;

        public void UpdateMax(double val)
        {
            if (val > Max)
                Max = val;
        }
    }
}
