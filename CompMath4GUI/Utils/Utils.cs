using CompMath4.Math;
using CompMath4.Math.Approximation;
using PeterO.Numbers;
using ScottPlot.Avalonia;
using System.Collections.Generic;
using System.Linq;

namespace CompMath4GUI.Utils
{
    public static class Utils
    {
        public static (bool IsApplicable, string ErrorMessage) CheckApplicability(Approximation app, IEnumerable<Point> points)
        {
            bool hasNegativeX = points.Any(p => p.X.Sign < 0);
            bool hasZeroX = points.Any(p => p.X.IsZero);

            bool hasZeroY = points.Any(p => p.Y.IsZero);
            bool allYPositive = points.All(p => p.Y.Sign > 0);
            bool allYNegative = points.All(p => p.Y.Sign < 0);
            bool yHasOneSign = allYPositive || allYNegative;

            if (app is LogarithmicApproximation)
            {
                if (hasNegativeX || hasZeroX)
                    return (false, "Невозможно применить логарифмическую аппроксимацию: все значения X должны быть строго больше 0.");
            }
            else if (app is ExponentialApproximation)
            {
                if (!yHasOneSign || hasZeroY)
                    return (false, "Невозможно применить экспоненциальную аппроксимацию: все значения Y должны быть одного знака и не равны 0.");
            }
            else if (app is PowerApproximation)
            {
                if (hasNegativeX || hasZeroX)
                    return (false, "Невозможно применить степенную аппроксимацию: все значения X должны быть строго больше 0.");

                if (!yHasOneSign || hasZeroY)
                    return (false, "Невозможно применить степенную аппроксимацию: все значения Y должны быть одного знака и не равны 0.");
            }

            return (true, string.Empty);
        }

        public static ScottPlot.Plottables.Scatter GenerateSmoothLine(AvaPlot targetPlot, Approximation app, double minX, double maxX)
        {
            int pointCount = 100;
            List<double> lineX = new();
            List<double> lineY = new();
            double step = (maxX - minX) / (pointCount - 1);

            for (int i = 0; i < pointCount; i++)
            {
                double x = minX + step * i;
                try
                {
                    double y = app.GetValue(EDecimal.FromDouble(x)).ToDouble();
                    if (!double.IsNaN(y) && !double.IsInfinity(y))
                    {
                        lineX.Add(x);
                        lineY.Add(y);
                    }
                }
                catch { }
            }

            var line = targetPlot.Plot.Add.Scatter(lineX.ToArray(), lineY.ToArray());
            line.MarkerSize = 0;
            line.LineWidth = 2;
            return line;
        }
    }
}
