using PeterO.Numbers;
using System.Text;

namespace CompMath4.Math.Approximation
{
    public class QuadraticApproximation : Approximation
    {
        public EDecimal A { get; private set; }
        public EDecimal B { get; private set; }
        public EDecimal C { get; private set; }

        public QuadraticApproximation(IEnumerable<Point> points) : base(points)
        {
        }

        public override void CalculateCoefficients()
        {
            var SX = Utils.CalculateXSum(Points);
            var SXX = Utils.CalculateXPowerNSum(Points, 2);
            var SXXX = Utils.CalculateXPowerNSum(Points, 3);
            var SXXXX = Utils.CalculateXPowerNSum(Points, 4);

            var SY = Utils.CalculateYSum(Points);
            var SXY = Utils.CalculateXYSum(Points);
            var SXXY = Utils.CalculateXPowerNYSum(Points, 2);

            EDecimal[,] A = {
                { N, SX, SXX },
                { SX, SXX, SXXX},
                { SXX, SXXX, SXXXX }
            };
            EDecimal[] B = { SY, SXY, SXXY };

            var coefficients = CramerSolver.Solve(A, B);

            this.C = coefficients[0];
            this.B = coefficients[1];
            this.A = coefficients[2];
        }

        public override EDecimal GetValue(EDecimal x)
        {
            return A * x * x + B * x + C;
        }

        public override string GetApproximationName()
        {
            return "Квадратическая аппроксимация";
        }

        public override string GetFormula()
        {
            var formula = new StringBuilder();

            formula.Append($"{Utils.RoundEDecimal(A)} * x^2");
            if (B.Sign >= 0)
            {
                formula.Append(" +");
            }

            formula.Append($" {Utils.RoundEDecimal(B)} * x");
            if (C.Sign >= 0)
            {
                formula.Append(" +");
            }

            formula.Append($" {Utils.RoundEDecimal(C)}");

            return formula.ToString();
        }
    }
}
