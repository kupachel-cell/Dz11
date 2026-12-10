using Dz11Tum.Classes;

namespace Dz10tum
{
    [DeveloperInfo("Хамматов Карим", DevelopmentDate = "01.12.2026")]
    public class RationalNumbers
    {
        int numerator { get; set; }
        int denominator { get; set; } = 1;

        public RationalNumbers(int Numerator, int Denominator = 1)
        {
            if (denominator == 0)
                throw new DivideByZeroException("Знаменатель не может быть равен нулю");

            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }
            int gcd = GetGcd(Math.Abs(numerator), denominator);
            numerator = Numerator / gcd;
            denominator = Denominator / gcd;
        }

        private static int GetGcd(int first, int second)
        {
            while (second != 0)
            {
                int remainder = first % second;
                first = second;
                second = remainder;
            }
            if (first == 0)
            {
                return 1;
            }
            return first;
        }

        public static bool operator ==(RationalNumbers a, RationalNumbers b)
        {
            if (ReferenceEquals(a, b))
            {
                return true;
            }
            if (a is null || b is null)
            {
                return false;
            }
            return a.numerator == b.numerator && a.denominator == b.denominator;
        }

        public static bool operator !=(RationalNumbers a, RationalNumbers b)
        {
            return !(a == b);
        }

        public static bool operator <(RationalNumbers a, RationalNumbers b)
        {
            return (long)a.numerator * b.denominator < (long)b.numerator * a.denominator;
        }

        public static bool operator >(RationalNumbers a, RationalNumbers b)
        {
            return (long)a.numerator * b.denominator > (long)b.numerator * a.denominator;
        }

        public static bool operator <=(RationalNumbers a, RationalNumbers b)
        {
            return !(a > b);
        }

        public static bool operator >=(RationalNumbers a, RationalNumbers b)
        {
            return !(a < b);
        }
        public static RationalNumbers operator +(RationalNumbers left, RationalNumbers right)
        {
            int newNumerator = left.numerator * right.denominator + right.numerator * left.denominator;
            int newDenominator = left.denominator * right.denominator;
            return new RationalNumbers(newNumerator, newDenominator);
        }

        public static RationalNumbers operator -(RationalNumbers left, RationalNumbers right)
        {
            int newNumerator = left.numerator * right.denominator - right.numerator * left.denominator;
            int newDenominator = left.denominator * right.denominator;
            return new RationalNumbers(newNumerator, newDenominator);
        }

        public static RationalNumbers operator -(RationalNumbers value)
        {
            return new RationalNumbers(-value.numerator, value.denominator);
        }

        public static RationalNumbers operator *(RationalNumbers left, RationalNumbers right)
        {
            int newNumerator = left.numerator * right.numerator;
            int newDenominator = left.denominator * right.denominator;
            return new RationalNumbers(newNumerator, newDenominator);
        }

        public static RationalNumbers operator /(RationalNumbers left, RationalNumbers right)
        {
            if (right.numerator == 0)
            {
                throw new DivideByZeroException("Деление на ноль.");
            }

            int newNumerator = left.numerator * right.denominator;
            int newDenominator = left.denominator * right.numerator;
            return new RationalNumbers(newNumerator, newDenominator);
        }

        public static RationalNumbers operator %(RationalNumbers left, RationalNumbers right)
        {
            if (right.numerator == 0)
            {
                throw new DivideByZeroException("Деление на ноль.");
            }

            int integerPart = (left.numerator * right.denominator) / (left.denominator * right.numerator);
            return left - right * new RationalNumbers(integerPart);
        }

        public static RationalNumbers operator ++(RationalNumbers value)
        {
            return value + new RationalNumbers(1);
        }

        public static RationalNumbers operator --(RationalNumbers value)
        {
            return value - new RationalNumbers(1);
        }
        public override bool Equals(object obj)
        {
            if (obj is RationalNumbers other)
            {
                return this == other;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(numerator, denominator);
        }

        public override string ToString()
        {
            if (denominator == 1)
            {
                return numerator.ToString();
            }
            return $"{numerator}/{denominator}";
        }

        public static RationalNumbers FromInt(int value)
        {
            return new RationalNumbers(value, 1);
        }

        public static RationalNumbers FromFloat(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                throw new ArgumentException("Невозможно преобразовать бесконечность или NaN в рациональную дробь.");
            }

            int numerator = (int)Math.Round(value * 10000);
            return new RationalNumbers(numerator,10000);
        }

        public int ToInt()
        {
            return numerator / denominator;
        }

        public float ToFloat()
        {
            return (float)numerator / denominator;
        }
    }
    }

