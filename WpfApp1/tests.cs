using Microsoft.VisualStudio.TestTools.UnitTesting;
using ExamScoreApp.Logic;
using System;
using System.Collections.Generic;

namespace ExamScoreTests
{
    [TestClass]
    public class ExamCalculatorTests
    {
        [TestMethod]
        public void CalculatePercentage_BasicLevel_Correct()
        {
            var scores = new Dictionary<int, int>
            {
                {1, 10}, {2, 15}, {3, 25}, {4, 0}, {5, 0}
            };
            double percent = ExamCalculator.CalculatePercentage(scores, "БУ");
            Assert.AreEqual(100.0, percent, 0.01);
        }

        [TestMethod]
        public void CalculatePercentage_ProfileLevel_Partial()
        {
            var scores = new Dictionary<int, int> { { 1, 5 }, { 2, 10 }, { 3, 15 }, { 4, 10 }, { 5, 0 } };
            double percent = ExamCalculator.CalculatePercentage(scores, "ПУ");
            // (5+10+15+10) / (10+15+25+25) = 40/75 ≈ 53.33%
            Assert.AreEqual(53.33, percent, 0.01);
        }

        [TestMethod]
        public void CalculatePercentage_FullLevel_Max()
        {
            var scores = new Dictionary<int, int> { { 1, 10 }, { 2, 15 }, { 3, 25 }, { 4, 25 }, { 5, 25 } };
            double percent = ExamCalculator.CalculatePercentage(scores, "ПУ+");
            Assert.AreEqual(100.0, percent);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CalculatePercentage_InvalidModuleScore_Throws()
        {
            var scores = new Dictionary<int, int> { { 1, 100 }, { 2, 15 }, { 3, 25 }, { 4, 25 }, { 5, 25 } };
            ExamCalculator.CalculatePercentage(scores, "ПУ+");
        }

        [TestMethod]
        public void GetGrade_80Percent_Returns5()
        {
            Assert.AreEqual(5, ExamCalculator.GetGrade(80));
            Assert.AreEqual(5, ExamCalculator.GetGrade(95));
        }

        [TestMethod]
        public void GetGrade_60Percent_Returns4()
        {
            Assert.AreEqual(4, ExamCalculator.GetGrade(60));
            Assert.AreEqual(4, ExamCalculator.GetGrade(79));
        }

        [TestMethod]
        public void GetGrade_40Percent_Returns3()
        {
            Assert.AreEqual(3, ExamCalculator.GetGrade(40));
            Assert.AreEqual(3, ExamCalculator.GetGrade(59));
        }

        [TestMethod]
        public void GetGrade_Less40_Returns2()
        {
            Assert.AreEqual(2, ExamCalculator.GetGrade(0));
            Assert.AreEqual(2, ExamCalculator.GetGrade(39));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetGrade_Negative_Throws()
        {
            ExamCalculator.GetGrade(-10);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetGrade_Above100_Throws()
        {
            ExamCalculator.GetGrade(120);
        }

        [TestMethod]
        public void GetModulesForLevel_Valid()
        {
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, ExamCalculator.GetModulesForLevel("БУ"));
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, ExamCalculator.GetModulesForLevel("ПУ"));
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, ExamCalculator.GetModulesForLevel("ПУ+"));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetModulesForLevel_Invalid_Throws()
        {
            ExamCalculator.GetModulesForLevel("НЕВЕРНЫЙ");
        }
    }
}