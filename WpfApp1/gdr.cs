using System;
using System.Collections.Generic;
using System.Windows;
using ExamScoreApp.Logic;

namespace ExamScoreApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                string level = rbBU.IsChecked == true ? "БУ" :
                               rbPU.IsChecked == true ? "ПУ" : "ПУ+";


                var scores = new Dictionary<int, int>
                {
                    { 1, ParseScore(tbModule1.Text, 1, 10) },
                    { 2, ParseScore(tbModule2.Text, 2, 15) },
                    { 3, ParseScore(tbModule3.Text, 3, 25) },
                    { 4, ParseScore(tbModule4.Text, 4, 25) },
                    { 5, ParseScore(tbModule5.Text, 5, 25) }
                };


                double percent = ExamCalculator.CalculatePercentage(scores, level);
                int grade = ExamCalculator.GetGrade(percent);


                var modules = ExamCalculator.GetModulesForLevel(level);
                int totalSum = 0;
                foreach (var m in modules)
                    totalSum += scores[m];

                tbResultSum.Text = $"Сумма баллов: {totalSum}";
                tbResultGrade.Text = $"Оценка: {grade} ({(percent: 0.00, 0)}%)";
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Непредвиденная ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private int ParseScore(string text, int moduleId, int max)
        {
            if (!int.TryParse(text, out int value))
                throw new ArgumentException($"Модуль {moduleId}: введите целое число");

            if (value < 0 || value > max)
                throw new ArgumentException($"Модуль {moduleId}: баллы от 0 до {max}");

            return value;
        }
    }
}