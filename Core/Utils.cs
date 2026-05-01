using PeterO.Numbers;

namespace CompMath4.Math
{
    public static class Utils
    {
        public static EDecimal CalculateXPowerNSum(IEnumerable<EDecimal> xValues, int n)
        {
            var powerX = xValues.Select(x => x.Pow(n, EContext.Decimal128));

            EDecimal sum = 0;

            foreach(var value in powerX)
            {
                sum += value;
            }

            return sum;
        }

        public static EDecimal CalculateXPowerNSum(IEnumerable<Point> points, int n)
        {
            var xValues = points.Select(p => p.X);
            return CalculateXPowerNSum(xValues, n);
        }

        public static EDecimal CalculateXSum(IEnumerable<Point> points)
        {
            return CalculateXPowerNSum(points, 1);
        }

        public static EDecimal CalculateXPowerNYSum(IEnumerable<EDecimal> xValues, IEnumerable<EDecimal> yValues, int n)
        {
            var powerX = xValues.Select(x => x.Pow(n, EContext.Decimal128));

            EDecimal sum = 0;
            foreach(var (x, y) in powerX.Zip(yValues))
            {
                sum += x * y;
            }

            return sum;
        }

        public static EDecimal CalculateXPowerNYSum(IEnumerable<Point> points, int n)
        {
            var xValues = points.Select(p => p.X);
            var yValues = points.Select(p => p.Y);

            return CalculateXPowerNYSum(xValues, yValues, n);
        }

        public static EDecimal CalculateXYSum(IEnumerable<Point> points)
        {
            return CalculateXPowerNYSum(points, 1);
        }

        public static EDecimal CalculateYSum(IEnumerable<EDecimal> yValues)
        {
            EDecimal sum = 0;
            foreach(var value in yValues)
            {
                sum += value;
            }
            return sum;
        }

        public static EDecimal CalculateYSum(IEnumerable<Point> points)
        {
            return CalculateYSum(points.Select(p => p.Y));
        }

        public static EDecimal RoundEDecimal(EDecimal value, int presion = 6)
        {
            return value.PreRound(EContext.ForPrecisionAndRounding(presion, ERounding.Ceiling));
        }
    }
}
