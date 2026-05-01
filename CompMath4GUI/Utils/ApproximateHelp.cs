using Avalonia.Controls;
using CompMath4.Math.Approximation;
using ScottPlot.Avalonia;

namespace CompMath4GUI.Utils
{
    public class ApproximateHelp
    {
        public string Name { get; set; }
        public AvaPlot Plot { get; set; }
        public Approximation Approximation { get; set; }
        public TextBlock Formula { get; set; }
        public TextBlock Deviation { get; set; }
        public TextBlock Pearson { get; set; }
        public TextBlock Error { get; set; }
        public TextBlock R2 { get; set; }
        public ItemsControl Table { get; set; }
    }
}
