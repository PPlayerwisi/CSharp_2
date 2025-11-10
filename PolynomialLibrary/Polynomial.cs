using System;
using System.Text;

namespace PolynomialLibrary
{
    public class Polynomial
    {
        private double[] _coefficients;
        public double[] Coefficients => (double[])_coefficients.Clone(); 

        public int Degree => _coefficients.Length - 1;

        public Polynomial()
        {
            _coefficients = new double[] { 0 };
        }

        public Polynomial(params double[] coeffs)
        {
            if (coeffs == null || coeffs.Length == 0)
            {
                _coefficients = new double[] { 0 };
            }
            else
            {
                _coefficients = (double[])coeffs.Clone();
            }
            Normalize();
        }
        public Polynomial(Polynomial other)
        {
            _coefficients = (double[])other._coefficients.Clone();
        }

        private void Normalize()
        {
            int i = _coefficients.Length - 1;

            while (i > 0 && _coefficients[i] == 0)
            {
                i--;
            }

            if (i == 0 && _coefficients[0] == 0)
            {
                _coefficients = new double[] { 0 };
                return;
            }

            if (i < _coefficients.Length - 1)
            {
                Array.Resize(ref _coefficients, i + 1);
            }
        }

        public double this[double x]
        {
            get
            {
                double result = 0;
                for (int i = _coefficients.Length - 1; i >= 0; i--)
                {
                    result = result * x + _coefficients[i];
                }
                return result;
            }
        }

        public double this[int index]
        {
            get
            {
                return (index >= 0 && index < _coefficients.Length) ? _coefficients[index] : 0;
            }
            set
            {
                if (index < 0)
                {
                    throw new IndexOutOfRangeException("Степінь полінома не може бути від'ємною.");
                }

                if (index >= _coefficients.Length)
                {
                    Array.Resize(ref _coefficients, index + 1);
                }

                _coefficients[index] = value;

                if (value == 0 && index == _coefficients.Length - 1)
                {
                    Normalize();
                }
            }
        }


        public static Polynomial operator +(Polynomial a, Polynomial b)
        {
            int maxDegree = Math.Max(a.Degree, b.Degree);
            double[] resultCoeffs = new double[maxDegree + 1];

            for (int i = 0; i <= maxDegree; i++)
            {
                resultCoeffs[i] = a[i] + b[i];
            }
            return new Polynomial(resultCoeffs);
        }

        public static Polynomial operator -(Polynomial a, Polynomial b)
        {
            int maxDegree = Math.Max(a.Degree, b.Degree);
            double[] resultCoeffs = new double[maxDegree + 1];

            for (int i = 0; i <= maxDegree; i++)
            {
                resultCoeffs[i] = a[i] - b[i];
            }
            return new Polynomial(resultCoeffs);
        }

        public static Polynomial operator *(Polynomial a, Polynomial b)
        {
            int resultDegree = a.Degree + b.Degree;
            double[] resultCoeffs = new double[resultDegree + 1];

            for (int i = 0; i <= a.Degree; i++)
            {
                for (int j = 0; j <= b.Degree; j++)
                {
                    resultCoeffs[i + j] += a[i] * b[j];
                }
            }
            return new Polynomial(resultCoeffs);
        }

        public static Polynomial operator +(Polynomial a, double num)
        {
            Polynomial result = new Polynomial(a);
            result[0] += num; 
            return result; 
        }

        public static Polynomial operator +(double num, Polynomial a)
        {
            return a + num;
        }
        public static Polynomial operator *(Polynomial a, double num)
        {
            double[] resultCoeffs = new double[a.Degree + 1];
            for (int i = 0; i <= a.Degree; i++)
            {
                resultCoeffs[i] = a[i] * num;
            }
            return new Polynomial(resultCoeffs);
        }

        public static Polynomial operator *(double num, Polynomial a)
        {
            return a * num;
        }

        public static bool operator ==(Polynomial a, Polynomial b)
        {
            if (ReferenceEquals(a, null))
            {
                return ReferenceEquals(b, null);
            }
            if (ReferenceEquals(b, null))
            {
                return false;
            }

            if (a.Degree != b.Degree)
            {
                return false;
            }

            for (int i = 0; i <= a.Degree; i++)
            {
                if (a[i] != b[i])
                {
                    return false;
                }
            }
            return true;
        }
        public static bool operator !=(Polynomial a, Polynomial b)
        {
            return !(a == b);
        }

        public static bool operator >(Polynomial a, Polynomial b)
        {
            return a.Degree > b.Degree;
        }

        public static bool operator <(Polynomial a, Polynomial b)
        {
            return a.Degree < b.Degree;
        }

        public static bool operator >=(Polynomial a, Polynomial b)
        {
            return a.Degree >= b.Degree;
        }

        public static bool operator <=(Polynomial a, Polynomial b)
        {
            return a.Degree <= b.Degree;
        }

        public static bool operator true(Polynomial p)
        {
            if (p.Degree == 0 && p[0] == 0)
            {
                return false;
            }
            return true;
        }

        public static bool operator false(Polynomial p)
        {
            if (p.Degree == 0 && p[0] == 0)
            {
                return true;
            }
            return false;
        }

        public static implicit operator Polynomial(double value)
        {
            return new Polynomial(value);
        }

        public static explicit operator int(Polynomial p)
        {
            return p.Degree;
        }

        public static explicit operator double[](Polynomial p)
        {
            return (double[])p._coefficients.Clone();
        }

        public override string ToString()
        {
            if (this.Degree == 0 && this[0] == 0)
            {
                return "0";
            }

            StringBuilder sb = new StringBuilder();

            for (int i = this.Degree; i >= 0; i--)
            {
                double c = this[i];
                if (c == 0)
                {
                    continue;
                }

                if (sb.Length > 0)
                {
                    sb.Append(c > 0 ? " + " : " - ");
                }
                else if (c < 0)
                {
                    sb.Append("-");
                }

                double absCoeff = Math.Abs(c);
                if (absCoeff != 1 || i == 0)
                {
                    sb.Append(absCoeff);
                }

                if (i > 0)
                {
                    sb.Append("x");
                    if (i > 1)
                    {
                        sb.Append($"^{i}");
                    }
                }
            }
            return sb.ToString();
        }

        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is Polynomial))
            {
                return false;
            }
            return this == (Polynomial)obj;
        }

        public override int GetHashCode()
        {
            return _coefficients.GetHashCode();
        }
    }
}