using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using ULMSWinFormsApp.Logic;

namespace ULMSWinFormsAppClient.Tests
{
    [TestClass]
    public class MarksCalculatorTests
    {
        private MarksCalculator _calculator;

        [TestInitialize]
        public void Setup()
        {
            _calculator = new MarksCalculator();
        }

        // TEST 1: Correct average of three marks
        [TestMethod]
        public void CalculateAverage_WithThreeMarks_ReturnsCorrectAverage()
        {
            var marks = new List<int> { 60, 70, 80 };
            double result = _calculator.CalculateAverage(marks);
            Assert.AreEqual(70.0, result, 0.001, "Average of 60,70,80 should be 70.0");
        }

        // TEST 2: Average that would be wrong with integer division
        [TestMethod]
        public void CalculateAverage_WithDecimalResult_ReturnsDecimal()
        {
            var marks = new List<int> { 65, 70, 80 };
            double result = _calculator.CalculateAverage(marks);
            Assert.AreEqual(71.67, result, 0.01, "Average should be 71.67, not truncated to 71.");
        }

        // TEST 3: Empty list should throw exception
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CalculateAverage_WithEmptyList_ThrowsArgumentException()
        {
            var marks = new List<int>();
            _calculator.CalculateAverage(marks); // Must throw
        }

        // TEST 4: Mark of 75 is valid
        [TestMethod]
        public void IsValidMark_With75_ReturnsTrue()
        {
            bool result = _calculator.IsValidMark(75);
            Assert.IsTrue(result, "75 is a valid mark.");
        }

        // TEST 5: Mark of 110 is invalid
        [TestMethod]
        public void IsValidMark_With110_ReturnsFalse()
        {
            bool result = _calculator.IsValidMark(110);
            Assert.IsFalse(result, "110 is above 100 and should be invalid.");
        }

        // TEST 6: Grade for 85 should be Distinction
        [TestMethod]
        public void GetGrade_With85_ReturnsDistinction()
        {
            string grade = _calculator.GetGrade(85);
            Assert.AreEqual("Distinction", grade, "85 should return Distinction.");
        }
    }
}
