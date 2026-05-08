using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ULMSWinFormsApp.Logic;

namespace ULMSWinFormsAppClient.Tests
{
    [TestClass]
    public class ReportServiceTests
    {
        private ReportService _service;

        [TestInitialize]
        public void Setup()
        {
            _service = new ReportService();
        }

        // TEST 1: Summary contains student name and average
        [TestMethod]
        public void GenerateSummary_WithValidData_ContainsNameAndAverage()
        {
            string result = _service.GenerateSummary("Thabo Mokoena", 72.50);
            Assert.IsTrue(result.Contains("Thabo Mokoena"), "Summary should contain the student name.");
            Assert.IsTrue(result.Contains("72.50"), "Summary should contain the formatted average.");
        }

        // TEST 2: Empty name should throw exception
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GenerateSummary_WithEmptyName_ThrowsException()
        {
            _service.GenerateSummary("", 65.0); // Must throw
        }

        // TEST 3: GetTopStudent returns correct name
        [TestMethod]
        public void GetTopStudent_WithThreeStudents_ReturnsHighestScorer()
        {
            var results = new Dictionary<string, double>
            {
                { "Sipho",  65.0 },
                { "Thabo",  82.0 },
                { "Lerato", 74.5 }
            };
            string top = _service.GetTopStudent(results);
            Assert.AreEqual("Thabo", top, "Thabo has the highest average and should be top student.");
        }
    }
}

