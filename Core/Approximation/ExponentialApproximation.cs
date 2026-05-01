using PeterO.Numbers;

namespace CompMath4.Math.Approximation
{
    public class ExponentialApproximation : Approximation
    {
        public EDecimal A { get; private set; }
        public EDecimal B { get; private set; }

        public ExponentialApproximation(IEnumerable<Point> points) : base(points)
        {
        }

        public override void CalculateCoefficients()
        {
            var logValues = Points.Select(p => new Point(p.X, p.Y.Log(EContext.Decimal128)));

            LinearApproximation liniearApproximation = new LinearApproximation(logValues);

            liniearApproximation.CalculateCoefficients();

            this.A = liniearApproximation.B.Exp(EContext.Decimal128);
            this.B = liniearApproximation.A;
        }

        public override EDecimal GetValue(EDecimal x)
        {
            return A * (B * x).Exp(EContext.Decimal128);
        }

        public override string GetApproximationName()
        {
            return "Экспоненциальная аппроксимация";
        }

        public override string GetFormula()
        {
            return $"{Utils.RoundEDecimal(A)} * e^({Utils.RoundEDecimal(B)} * x)";
        }
    }
}
