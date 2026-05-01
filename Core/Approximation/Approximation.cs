using PeterO.Numbers;

namespace CompMath4.Math.Approximation
{
    public abstract class Approximation
    {
        public IEnumerable<Point> Points { get; }
        protected int N { get; }

        public Approximation(IEnumerable<Point> points)
        {
            Points = points;
            N = points.Count();
        }

        public abstract void CalculateCoefficients();

        public abstract EDecimal GetValue(EDecimal x);

        public abstract string GetApproximationName();

        public abstract string GetFormula();

        public EDecimal StandartDeviation()
        {
            var sum = CalculateDeviation();

            return sum.Divide(N, EContext.Decimal128).Sqrt(EContext.Decimal128);
        }

        public EDecimal DeterminationCoefficient()
        {
            var predicts = Points.Select(p => GetValue(p.X));

            EDecimal avgPredicts = 0;
            foreach(var predict in predicts)
            {
                avgPredicts += predict;
            }

            avgPredicts = avgPredicts.Divide(N, EContext.Decimal128);


            var denominators = Points.Select(p => (p.Y - avgPredicts) * (p.Y - avgPredicts));

            var numerators = Points.Select(p => p.Y).Zip(predicts, (y, pred) => (y - pred) * (y - pred));

            EDecimal denominator = 0, numerator = 0;

            foreach(var (denominatorValue, numeratorValue) in denominators.Zip(numerators))
            {
                denominator += denominatorValue;
                numerator += numeratorValue;
            }

            return 1 - numerator.Divide(denominator, EContext.Decimal128);
        }

        public EDecimal CalculateDeviation()
        {
            var predicts = Points.Select(p => GetValue(p.X));

            var squares = Points.Select(p => p.Y).Zip(predicts, (y, pred) => (y - pred) * (y - pred));

            EDecimal sum = 0;

            foreach (var value in squares)
            {
                sum += value;
            }

            return sum;
        }
    }
}
