using PeterO.Numbers;

namespace CompMath4.Math
{
    public class Point
    {
        public EDecimal X { get; }
        public EDecimal Y { get; }
        public Point(EDecimal x, EDecimal y)
        {
            X = x;
            Y = y;
        }
    }
}
