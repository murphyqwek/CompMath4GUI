using PeterO.Numbers;

namespace CompMath4.Math.Approximation
{
    public class PowerApproximation : Approximation
    {
        public EDecimal A { get; private set; }
        public EDecimal B { get; private set; }

        public PowerApproximation(IEnumerable<Point> points) : base(points)
        {
        }

        public override void CalculateCoefficients()
        {
            var logValues = Points.Select(p => new Point(p.X.Log(EContext.Decimal128), p.Y.Log(EContext.Decimal128)));

            LinearApproximation liniearApproximation = new LinearApproximation(logValues);

            liniearApproximation.CalculateCoefficients();

            this.A = liniearApproximation.B.Exp(EContext.Decimal128);
            this.B = liniearApproximation.A;
        }

        public override EDecimal GetValue(EDecimal x)
        {
            return A * x.Pow(B, EContext.Decimal128);
        }

        public override string GetApproximationName()
        {
            return "Степенная аппроксимация";
        }

        public override string GetFormula()
        {
            return $"{Utils.RoundEDecimal(A)} * x^({Utils.RoundEDecimal(B)})";
        }
    }
}
