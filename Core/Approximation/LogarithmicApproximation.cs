using PeterO.Numbers;
using System.Text;

namespace CompMath4.Math.Approximation
{
    public class LogarithmicApproximation : Approximation
    {
        public EDecimal A { get; private set; }
        public EDecimal B { get; private set; }

        public LogarithmicApproximation(IEnumerable<Point> points) : base(points)
        {
        }

        public override void CalculateCoefficients()
        {
            var logValues = Points.Select(p => new Point(p.X.Log(EContext.Decimal128), p.Y));

            LinearApproximation liniearApproximation = new LinearApproximation(logValues);

            liniearApproximation.CalculateCoefficients();

            this.A = liniearApproximation.A;
            this.B = liniearApproximation.B;
        }

        public override EDecimal GetValue(EDecimal x)
        {
            return A * x.Log(EContext.Decimal128) + B; 
        }

        public override string GetApproximationName()
        {
            return "Логарифмическая аппроксимация";
        }

        public override string GetFormula()
        {
            var formula = new StringBuilder();

            formula.Append($"{Utils.RoundEDecimal(A)} * ln(x)");
            if (B.Sign >= 0)
            {
                formula.Append(" +");
            }

            formula.Append($" {Utils.RoundEDecimal(B)}");

            return formula.ToString();
        }
    }
}
