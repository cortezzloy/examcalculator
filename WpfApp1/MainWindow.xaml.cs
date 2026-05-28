using System;
using System.Collections.Generic;

namespace ExamScoreApp.Logic
{
    public static class ExamCalculator
    {

        public static readonly Dictionary<int, int> MaxScores = new()
        {
            { 1, 10 },
            { 2, 15 },
            { 3, 25 },
            { 4, 25 },
            { 5, 25 }
        };


        public static List<int> GetModulesForLevel(string level)
        {
            return level switch
            {
                "БУ" => new List<int> { 1, 2, 3 },
                "ПУ" => new List<int> { 1, 2, 3, 4 },
                "ПУ+" => new List<int> { 1, 2, 3, 4, 5 },
                _ => throw new ArgumentException("Некорректный уровень экзамена")
            };
        }


        public static double CalculatePercentage(Dictionary<int, int> userScores, string level)
        {
            var modules = GetModulesForLevel(level);
            int totalMax = 0;
            int totalUser = 0;

            foreach (int mod in modules)
            {
                if (!userScores.ContainsKey(mod))
                    throw new ArgumentException($"Отсутствуют баллы для модуля {mod}");

                if (userScores[mod] < 0 || userScores[mod] > MaxScores[mod])
                    throw new ArgumentException($"Баллы модуля {mod} должны быть от 0 до {MaxScores[mod]}");

                totalMax += MaxScores[mod];
                totalUser += userScores[mod];
            }

            if (totalMax == 0) return 0;
            return (double)totalUser / totalMax * 100;
        }


        public static int GetGrade(double percentage)
        {
            if (percentage < 0 || percentage > 100)
                throw new ArgumentException("Процент должен быть в диапазоне 0-100");

            if (percentage >= 80) return 5;
            if (percentage >= 60) return 4;
            if (percentage >= 40) return 3;
            return 2;
        }
    }
}