using System;
using System.Globalization;

namespace Lab1.ComplexNumbers
{
    public class ComplexNumber
    {
        private const double ComparisonEpsilon = 1e-9;

        public double Real { get; set; }
        public double Imaginary { get; set; }

        public ComplexNumber() : this(0.0, 0.0) { }
        public ComplexNumber(double real) : this(real, 0.0) { }
        public ComplexNumber(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        public ComplexNumber Add(ComplexNumber other)
        {
            ValidateOther(other);
            return new ComplexNumber(Real + other.Real, Imaginary + other.Imaginary);
        }

        public ComplexNumber Subtract(ComplexNumber other)
        {
            ValidateOther(other);
            return new ComplexNumber(Real - other.Real, Imaginary - other.Imaginary);
        }

        public ComplexNumber Multiply(ComplexNumber other)
        {
            ValidateOther(other);
            double real = Real * other.Real - Imaginary * other.Imaginary;
            double imag = Real * other.Imaginary + Imaginary * other.Real;
            return new ComplexNumber(real, imag);
        }

        public ComplexNumber Add(double real) => new ComplexNumber(Real + real, Imaginary);

        public ComplexNumber Multiply(double real) => new ComplexNumber(Real * real, Imaginary * real);

        public double Magnitude() => Math.Sqrt(Real * Real + Imaginary * Imaginary);

        public double Argument()
        {
            if (Math.Abs(Real) <= ComparisonEpsilon && Math.Abs(Imaginary) <= ComparisonEpsilon)
            {
                throw new InvalidOperationException("Аргумент не визначений для нульового комплексного числа.");
            }
            return Math.Atan2(Imaginary, Real);
        }

        public override bool Equals(object obj)
        {
            if (!(obj is ComplexNumber other))
            {
                return false;
            }
            return Math.Abs(Real - other.Real) <= ComparisonEpsilon &&
                   Math.Abs(Imaginary - other.Imaginary) <= ComparisonEpsilon;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 31 + Math.Round(Real / ComparisonEpsilon).GetHashCode();
                hash = hash * 31 + Math.Round(Imaginary / ComparisonEpsilon).GetHashCode();
                return hash;
            }
        }

        public override string ToString()
        {
            var culture = CultureInfo.InvariantCulture;
            string realStr = Real.ToString("0.##", culture);
            string imagAbsStr = Math.Abs(Imaginary).ToString("0.##", culture);
            char sign = Imaginary >= 0 ? '+' : '-';
            return $"{realStr} {sign} {imagAbsStr}i";
        }

        private static void ValidateOther(ComplexNumber other)
        {
            if (other == null)
            {
                throw new ArgumentNullException(nameof(other));
            }
        }
    }
}