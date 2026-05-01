using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using CompMath4.Math;
using CompMath4.Math.Approximation;
using CompMath4GUI.Utils;
using PeterO.Numbers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;

namespace CompMathUI;

public partial class MainWindow : Window
{
    public ObservableCollection<InputRow> InputPoints { get; set; } = new();
    public List<ApproximateHelp> ApproximateHelps = new();
    private List<Point> _currentPoints = new();
    private List<Approximation> _successfulApproximations = new();

    public MainWindow()
    {
        InitializeComponent();

        for (int i = 1; i <= 8; i++)
        {
            InputPoints.Add(new InputRow { Index = i });
        }

        PointsItemsControl.ItemsSource = InputPoints;
    }

    private void UploadApproximateHelps(IEnumerable<Point> points)
    {
        ApproximateHelps.Clear();
        ApproximateHelps.Add(new ApproximateHelp() { Name = "Линейная", Plot = PlotLinear, Approximation = new LinearApproximation(points), Formula = TxtFormulaLinear, Deviation = TxtDeviationLinear, Pearson = TxtPearson, Error = TxtErrorLinear, R2 = TxtR2Linear, Table = TableLinear });
        ApproximateHelps.Add(new ApproximateHelp() { Name = "Квадратичная", Plot = PlotQuadratic, Approximation = new QuadraticApproximation(points), Formula = TxtFormulaQuadratic, Deviation = TxtDeviationQuadratic, Error = TxtErrorQuadratic, R2 = TxtR2Quadratic, Table = TableQuadratic });
        ApproximateHelps.Add(new ApproximateHelp() { Name = "Кубическая", Plot = PlotCubic, Approximation = new CubicApproximation(points), Formula = TxtFormulaCubic, Deviation = TxtDeviationCubic, Error = TxtErrorCubic, R2 = TxtR2Cubic, Table = TableCubic });
        ApproximateHelps.Add(new ApproximateHelp() { Name = "Экспоненциальная", Plot = PlotExponential, Approximation = new ExponentialApproximation(points), Formula = TxtFormulaExponential, Deviation = TxtDeviationExponential, Error = TxtErrorExponential, R2 = TxtR2Exponential, Table = TableExponential });
        ApproximateHelps.Add(new ApproximateHelp() { Name = "Степенная", Plot = PlotPower, Approximation = new PowerApproximation(points), Formula = TxtFormulaPower, Deviation = TxtDeviationPower, Error = TxtErrorPower, R2 = TxtR2Power, Table = TablePower });
        ApproximateHelps.Add(new ApproximateHelp() { Name = "Логарифмическая", Plot = PlotLogarithmic, Approximation = new LogarithmicApproximation(points), Formula = TxtFormulaLogarithmic, Deviation = TxtDeviationLogarithmic, Error = TxtErrorLogarithmic, R2 = TxtR2Logarithmic, Table = TableLogarithmic });
    }

    private void BtnAddRow_Click(object? sender, RoutedEventArgs e)
    {
        if (InputPoints.Count < 12)
        {
            InputPoints.Add(new InputRow { Index = InputPoints.Count + 1 });
        }
        else
        {
            ShowErrorDialog("Достигнуто максимальное количество точек (12).");
        }
    }

    private void BtnCalculate_Click(object? sender, RoutedEventArgs e)
    {
        TxtInputError.Text = "";
        foreach (var p in InputPoints) p.HasError = false;

        bool hasErrors = false;
        foreach (var point in InputPoints)
        {
            if (string.IsNullOrEmpty(point.X) || string.IsNullOrEmpty(point.Y))
            {
                point.HasError = true;
                hasErrors = true;
            }
        }

        if (hasErrors)
        {
            TxtInputError.Text = "Ошибка ввода: не все поля заполнены";
            return;
        }

        foreach (var point in InputPoints)
        {
            try
            {
                EDecimal.FromString(point.X?.Replace(',', '.'));
                EDecimal.FromString(point.Y?.Replace(',', '.'));
            } catch
            {
                point.HasError = true;
                hasErrors = true;
            }
        }

        if (hasErrors)
        {
            TxtInputError.Text = "Ошибка ввода: некоторые поля содержат не только числа";
            return;
        }

        if (InputPoints.Count < 8)
        {
            TxtInputError.Text = "Нужно минимум 8 точек";
            return;
        }



        _currentPoints = InputPoints.Select(p => new Point(EDecimal.FromString(p.X?.Replace(',', '.')), EDecimal.FromString(p.Y?.Replace(',', '.')))).ToList();
        Approximate();
    }

    private void Approximate()
    {
        UploadApproximateHelps(_currentPoints);
        _successfulApproximations.Clear();

        double[] dataX = _currentPoints.Select(p => p.X.ToDouble()).ToArray();
        double[] dataY = _currentPoints.Select(p => p.Y.ToDouble()).ToArray();
        double minX = dataX.Min();
        double maxX = dataX.Max();

        PlotAll.Plot.Clear();
        var allScatter = PlotAll.Plot.Add.Scatter(dataX, dataY);
        allScatter.LineWidth = 0;
        allScatter.MarkerSize = 10;

        foreach (var appHelp in ApproximateHelps)
        {
            appHelp.Error.Text = "";
            appHelp.Formula.Text = "Формула: —";
            appHelp.Deviation.Text = "СКО: —";
            appHelp.R2.Text = "R²: —";
            if (appHelp.Pearson != null) appHelp.Pearson.Text = "Коэфф. Пирсона: —";
            appHelp.Table.ItemsSource = null;
            appHelp.Plot.Plot.Clear();

            var res = CompMath4GUI.Utils.Utils.CheckApplicability(appHelp.Approximation, appHelp.Approximation.Points);

            if(!res.IsApplicable)
            {
                appHelp.Error.Text = res.ErrorMessage;
                continue;
            }

            try
            {
                var approximation = appHelp.Approximation;

                if ((approximation is LogarithmicApproximation || approximation is PowerApproximation) && dataX.Any(x => x <= 0))
                    throw new Exception("Недопустимые значения X для данной функции.");

                approximation.CalculateCoefficients();
                _successfulApproximations.Add(approximation);

  
                appHelp.Formula.Text = "Формула: " + approximation.GetFormula();
                var deviation = CompMath4.Math.Utils.RoundEDecimal(approximation.StandartDeviation());
                appHelp.Deviation.Text = "СКО: " + deviation.ToString();
                var r2 = CompMath4.Math.Utils.RoundEDecimal(approximation.DeterminationCoefficient());
                appHelp.R2.Text = "R²: " + r2.ToString() + ". " + Intepritaion.GetDeterminationIntepritaion(r2);

                if (approximation is LinearApproximation)
                {
                    var pearson = CompMath4.Math.Utils.RoundEDecimal(CorrelationCoefficient.Calculate(_currentPoints));
                    appHelp.Pearson?.Text = "Коэфф. Пирсона: " + pearson.ToString() + ". " + Intepritaion.GetPearsonIntepritaion(pearson);
                }

                var tableRows = new List<ResultRow>();
                foreach (var p in _currentPoints)
                {
                    double valX = p.X.ToDouble();
                    double valY = p.Y.ToDouble();
                    double phi = approximation.GetValue(p.X).ToDouble();
                    tableRows.Add(new ResultRow { X = valX, Y = valY, Phi = phi, Epsilon = phi - valY });
                }
                appHelp.Table.ItemsSource = tableRows;

                var scatter = appHelp.Plot.Plot.Add.Scatter(dataX, dataY);
                scatter.LineWidth = 0;
                scatter.MarkerSize = 10;

                CompMath4GUI.Utils.Utils.GenerateSmoothLine(appHelp.Plot, approximation, minX, maxX);
                appHelp.Plot.Refresh();
                appHelp.Plot.Plot.Axes.AutoScale();

                var lineOnAll = CompMath4GUI.Utils.Utils.GenerateSmoothLine(PlotAll, approximation, minX, maxX);
                lineOnAll.LegendText = appHelp.Name;

            }
            catch
            {
                appHelp.Error.Text = "Невозможно вычислить (возможно определитель равен 0 или недопустимые данные).";
                appHelp.Plot.Refresh();
            }
        }

        PlotAll.Plot.ShowLegend();
        PlotAll.Refresh();
        PlotAll.Plot.Axes.AutoScale();

        if (_successfulApproximations.Any())
        {
            var best = _successfulApproximations.OrderBy(a => a.StandartDeviation()).First();
            TxtBestApproximation.Text = best.GetApproximationName();
        }
        else
        {
            TxtBestApproximation.Text = "Нет данных";
            ShowErrorDialog("Данные нельзя аппроксимировать реализованными в программе функциями.");
        }
    }

    private async void BtnImport_Click(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null) return;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Выберите файл с точками",
            AllowMultiple = false
        });

        if (files.Count == 0) return;

        string filePath = files[0].Path.LocalPath;

        try
        {
            string[] lines = File.ReadAllLines(filePath);

            if (lines.Length == 0)
            {
                ShowErrorDialog("Файл пуст");
                return;
            }

            var tempRows = new List<InputRow>();
            int pointsCount = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();

                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != 2)
                {
                    ShowErrorDialog($"Строка {i + 1} должна содержать ровно две координаты (X и Y), разделенные пробелом");
                    return;
                }

                string strX = parts[0].Replace(',', '.');
                string strY = parts[1].Replace(',', '.');

                try
                {
                    EDecimal.FromString(strX);
                }
                catch
                {
                    ShowErrorDialog($"Неверный формат X на строке {i + 1} ('{parts[0]}'). Должно быть число");
                    return;
                }

                try
                {
                    EDecimal.FromString(strY);
                }
                catch
                {
                    ShowErrorDialog($"Неверный формат Y на строке {i + 1} ('{parts[1]}'). Должно быть число");
                    return;
                }

                pointsCount++;

                if (pointsCount > 12)
                {
                    ShowErrorDialog("В файле слишком много данных. Максимально допустимо 12 точек");
                    return;
                }

                tempRows.Add(new InputRow
                {
                    Index = pointsCount,
                    X = strX,
                    Y = strY
                });
            }

            if (pointsCount < 8)
            {
                ShowErrorDialog($"В файле недостаточно точек. Найдено: {pointsCount}, требуется минимум 8");
                return;
            }

            InputPoints.Clear();
            foreach (var row in tempRows)
            {
                InputPoints.Add(row);
            }

            ShowDialog($"Файл успешно прочитан. Считано точек: {pointsCount}", "Успех");
        }
        catch (UnauthorizedAccessException)
        {
            ShowErrorDialog("Ошибка доступа: У программы нет прав на чтение этого файла");
        }
        catch (IOException ex)
        {
            ShowErrorDialog($"Ошибка при чтении файла: {ex.Message}");
        }
        catch (Exception ex)
        {
            ShowErrorDialog($"Произошла непредвиденная ошибка: {ex.Message}");
        }
    }

    private void BtnRemoveRow_Click(object? sender, RoutedEventArgs e)
    {
        if (InputPoints.Count <= 8)
        {
            ShowErrorDialog("Минимальное количество точек - 8. Вы не можете удалить больше.");
            return;
        }

        if (sender is Button btn && btn.DataContext is InputRow rowToDelete)
        {
            InputPoints.Remove(rowToDelete);
            UpdateRowIndices();
        }
    }

    private void UpdateRowIndices()
    {
        for (int i = 0; i < InputPoints.Count; i++)
        {
            InputPoints[i].Index = i + 1;
        }
    }


    private async void BtnExport_Click(object? sender, RoutedEventArgs e)
    {
        if (_successfulApproximations.Count == 0)
        {
            ShowErrorDialog("Сначала рассчитайте данные!");
            return;
        }

        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null) return;

        var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Выберите папку для сохранения результатов",
            AllowMultiple = false
        });

        if (folders.Count == 0) return;

        string folderPath = folders[0].Path.LocalPath;
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
        string saveDir = Path.Combine(folderPath, $"Export_{timestamp}");

        try
        {
            Directory.CreateDirectory(saveDir);

            var log = new System.Text.StringBuilder();
            log.AppendLine(new string('=', 20));
            var best = _successfulApproximations.OrderBy(a => a.StandartDeviation()).First();
            log.AppendLine($"Лучшая аппроксимация: {best.GetApproximationName()}");
            log.AppendLine($"Формула: {best.GetFormula()}");
            log.AppendLine(new string('=', 20));
            log.AppendLine("\n");

            foreach (var app in _successfulApproximations)
            {
                log.AppendLine(new string('=', 55));
                log.AppendLine(app.GetApproximationName().ToUpper());
                log.AppendLine($"Формула: {app.GetFormula()}");
                log.AppendLine(new string('-', 55));
                log.AppendLine($"| {"x_i",10} | {"y_i",10} | {"φ(x_i)",10} | {"ε_i",10} |");

                foreach (var p in _currentPoints)
                {
                    double xi = p.X.ToDouble();
                    double yi = p.Y.ToDouble();
                    double phi = app.GetValue(p.X).ToDouble();
                    double epsilon = phi - yi;
                    log.AppendLine($"| {xi,10:F6} | {yi,10:F6} | {phi,10:F6} | {epsilon,10:F6} |");
                }

                log.AppendLine(new string('=', 55));
                log.AppendLine("Мера отклонения S: " + CompMath4.Math.Utils.RoundEDecimal(app.CalculateDeviation()));
                log.AppendLine("Коэффициент детерминации: " + CompMath4.Math.Utils.RoundEDecimal(app.DeterminationCoefficient()));
                log.AppendLine("СКО: " + CompMath4.Math.Utils.RoundEDecimal(app.StandartDeviation()));
                log.AppendLine("\n");
            }

            File.WriteAllText(Path.Combine(saveDir, "log.txt"), log.ToString());

            foreach (var appHelp in ApproximateHelps)
            {
                if (_successfulApproximations.Contains(appHelp.Approximation))
                {
                    appHelp.Plot.Plot.SavePng(Path.Combine(saveDir, $"{appHelp.Name}.png"), 800, 600);
                }
            }

            PlotAll.Plot.SavePng(Path.Combine(saveDir, "Все_графики.png"), 800, 600);

            ShowDialog($"Результаты и графики сохранены в папку:\n{saveDir}", "Успешный экспорт");
        }
        catch (Exception ex)
        {
            ShowErrorDialog($"Ошибка при экспорте: {ex.Message}");
        }
    }

    private async void ShowErrorDialog(string message)
    {
        ShowDialog(message, "Ошибка");
    }

    private async void ShowDialog(string message, string title)
    {
        var dialog = new Window
        {
            Title = title,
            Width = 350,
            Height = 100,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false
        };

        var panel = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 20 };
        panel.Children.Add(new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap });

        var okButton = new Button { Content = "ОК" };
        okButton.Click += (s, e) => dialog.Close();
        panel.Children.Add(okButton);

        dialog.Content = panel;
        await dialog.ShowDialog(this);
    }
}