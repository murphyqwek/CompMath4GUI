using PeterO.Numbers;
using System.Text;

namespace CompMath4.Math.Approximation
{
    public class LinearApproximation : Approximation
    {
        public EDecimal A { get; private set; }
        public EDecimal B { get; private set; }

        public LinearApproximation(IEnumerable<Point> points) : base(points)
        {
        }

        public override void CalculateCoefficients()
        {
            var SX = Utils.CalculateXSum(Points);
            var SXX = Utils.CalculateXPowerNSum(Points, 2);

            var SY = Utils.CalculateYSum(Points);
            var SXY = Utils.CalculateXPowerNYSum(Points, 1);

            EDecimal[,] A = {
                { N, SX },
                { SX, SXX }
            };

            EDecimal[] B = { SY, SXY };

            var coefficients = CramerSolver.Solve(A, B);

            this.A = coefficients[1];
            this.B = coefficients[0];
        }

        public override EDecimal GetValue(EDecimal x)
        {
            return A * x + B;
        }

        public override string GetApproximationName()
        {
            return "Линейная аппроксимация";
        }

        public override string GetFormula()
        {
            var formula = new StringBuilder();
            formula.Append($"{Utils.RoundEDecimal(A)} * x");
            if (B.Sign >= 0)
            {
                formula.Append(" +");
            }

            formula.Append($" {Utils.RoundEDecimal(B)}");

            return formula.ToString();
        }
    }
}
