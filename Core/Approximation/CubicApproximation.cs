using PeterO.Numbers;
using System.Text;

namespace CompMath4.Math.Approximation
{
    public class CubicApproximation : Approximation
    {
        public EDecimal A { get; private set; }
        public EDecimal B { get; private set; }
        public EDecimal C { get; private set; }
        public EDecimal D { get; private set; }

        public CubicApproximation(IEnumerable<Point> points) : base(points)
        {
        }

        public override void CalculateCoefficients()
        {
            var SX = Utils.CalculateXSum(Points);
            var SXX = Utils.CalculateXPowerNSum(Points, 2);
            var SXXX = Utils.CalculateXPowerNSum(Points, 3);
            var SXXXX = Utils.CalculateXPowerNSum(Points, 4);
            var SXXXXX = Utils.CalculateXPowerNSum(Points, 5);
            var SXXXXXX = Utils.CalculateXPowerNSum(Points, 6);

            var SY = Utils.CalculateYSum(Points);
            var SXY = Utils.CalculateXYSum(Points);
            var SXXY = Utils.CalculateXPowerNYSum(Points, 2);
            var SXXXY = Utils.CalculateXPowerNYSum(Points, 3);

            EDecimal[,] A = {
                { EDecimal.FromInt32(N), SX, SXX, SXXX },
                { SX, SXX, SXXX, SXXXX },
                { SXX, SXXX, SXXXX, SXXXXX },
                { SXXX, SXXXX, SXXXXX, SXXXXXX }
            };

            EDecimal[] B = { SY, SXY, SXXY, SXXXY };

            var coefficients = CramerSolver.Solve(A, B);

            this.D = coefficients[0];
            this.C = coefficients[1];
            this.B = coefficients[2];
            this.A = coefficients[3];
        }
        public override EDecimal GetValue(EDecimal x)
        {
            return A * x * x * x + B * x * x + C * x + D;
        }

        public override string GetApproximationName()
        {
            return "Кубическая аппроксимация";
        }

        public override string GetFormula()
        {
            var formula = new StringBuilder();

            formula.Append($"{Utils.RoundEDecimal(A)} * x^3");
            if(B.Sign >= 0)
            {
                formula.Append(" +");
            }

            formula.Append($" {Utils.RoundEDecimal(B)} * x^2");
            if (C.Sign >= 0)
            {
                formula.Append(" +");
            }

            formula.Append($" {Utils.RoundEDecimal(C)} * x");
            if(D.Sign >= 0)
            {
                formula.Append(" +");
            }

            formula.Append($" {Utils.RoundEDecimal(D)}");

            return formula.ToString();
        }
    }
}
