using PeterO.Numbers;

namespace CompMath4GUI.Utils
{
    public static class Intepritaion
    {
        public static string GetDeterminationIntepritaion(EDecimal r2)
        {
            if (r2.CompareTo(EDecimal.FromDouble(0.5)) < 0)
            {
                return "Точность аппроксимации недостаточна, нужна другая модель";
            }
            else if (r2.CompareTo(EDecimal.FromDouble(0.75)) < 0)
            {
                return "Модель слабо описывает данные";
            }
            else if (r2.CompareTo(EDecimal.FromDouble(0.95)) < 0)
            {
                return "Модель в целом адекватно описывает данные";
            }
            else
            {
                return "Модель хорошо описывает данные";
            }
        }

        public static string GetPearsonIntepritaion(EDecimal pearson)
        {
            if (pearson.CompareTo(EDecimal.FromDouble(0.3)) < 0)
            {
                return "Связь слабая";
            }
            else if (pearson.CompareTo(EDecimal.FromDouble(0.5)) < 0)
            {
                return "Связь умеренная";
            }
            else if (pearson.CompareTo(EDecimal.FromDouble(0.7)) < 0)
            {
                return "Связь высокая";
            }
            else
            {
                return "Связь весьма высокая";
            }
        }
    }
}
