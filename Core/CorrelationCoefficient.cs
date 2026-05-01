using PeterO.Numbers;

namespace CompMath4.Math
{
    public static class CorrelationCoefficient
    {
        public static EDecimal Calculate(IEnumerable<Point> points)
        {
            int n = points.Count();
            EDecimal sumX = 0, sumY = 0, sumXY = 0, sumX2 = 0, sumY2 = 0;
            foreach (var point in points)
            {
                sumX += point.X;
                sumY += point.Y;
                sumXY += point.X * point.Y;
                sumX2 += point.X * point.X;
                sumY2 += point.Y * point.Y;
            }
            EDecimal numerator = n * sumXY - sumX * sumY;
            EDecimal denominator = ((n * sumX2 - sumX * sumX) * (n * sumY2 - sumY * sumY)).Sqrt(EContext.Decimal128);
            return numerator.Divide(denominator, EContext.Decimal128);
        }
    }
}
