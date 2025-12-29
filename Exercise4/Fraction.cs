using System;

namespace Exercise4
{
    public class Fraction
    {
        public int Numerator { get; private set; }//מונה
        public int Denominator { get; private set; }//מכנה

        // בנאי
        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Cannot divide by zero");

            Numerator = numerator;
            Denominator = denominator;

            Simplify(); // צמצום השבר בעת היצירה
        }


        // --- אלגוריתם עזר למציאת מחלק משותף מקסימלי (GCD) ---
        // זו לוגיקה מתמטית: מוצאת את המספר הכי גדול שמחלק את שני המספרים
        private int GCD(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        // פונקציה שמצמצמת את השבר
        private void Simplify()
        {
            int gcd = GCD(Numerator, Denominator);

            Numerator /= gcd;
            Denominator /= gcd;

            // העברת המינוס למונה אם המכנה שלילי
            if (Denominator < 0)
            {
                Numerator = -Numerator;
                Denominator = -Denominator;
            }
        }


        // --- אופרטורים לחיבור וחיסור שברים ---

        public static Fraction operator +(Fraction a, Fraction b)
        {
            int newNumerator = (a.Numerator * b.Denominator) + (b.Numerator * a.Denominator);
            int newDenominator = a.Denominator * b.Denominator;
            return new Fraction(newNumerator, newDenominator);
        }

        public static Fraction operator -(Fraction a, Fraction b)
        {
            int newNumerator = (a.Numerator * b.Denominator) - (b.Numerator * a.Denominator);
            int newDenominator = a.Denominator * b.Denominator;
            return new Fraction(newNumerator, newDenominator);
        }

        // הדפסה נוחה
        public override string ToString()
        {
            if (Denominator == 1) return Numerator.ToString();
            return $"{Numerator}/{Denominator}";
        }
    }
}