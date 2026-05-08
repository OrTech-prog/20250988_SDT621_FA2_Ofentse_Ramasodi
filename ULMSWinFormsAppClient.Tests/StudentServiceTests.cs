using Microsoft.VisualStudio.TestTools.UnitTesting;
using ULMSWinFormsApp.Logic;

namespace ULMSWinFormsAppClient.Tests
{
    [TestClass]
    public class StudentServiceTests
    {
        private StudentService _service;

        [TestInitialize]
        public void Setup()
        {
            _service = new StudentService();
        }

        // TEST 1: Valid name should return true
        [TestMethod]
        public void IsValidName_WithValidName_ReturnsTrue()
        {
            bool result = _service.IsValidName("Sipho Dlamini");
            Assert.IsTrue(result, "A proper name should be valid.");
        }

        // TEST 2: Name with numbers should return false
        [TestMethod]
        public void IsValidName_WithNumbersInName_ReturnsFalse()
        {
            bool result = _service.IsValidName("Sipho123");
            Assert.IsFalse(result, "A name containing numbers should be invalid.");
        }

        // TEST 3: Valid student number S1001 should return true
        [TestMethod]
        public void IsValidStudentNumber_WithValidFormat_ReturnsTrue()
        {
            bool result = _service.IsValidStudentNumber("S1001");
            Assert.IsTrue(result, "S1001 is a valid student number.");
        }

        // TEST 4: Valid email should return true
        [TestMethod]
        public void IsValidEmail_WithValidEmail_ReturnsTrue()
        {
            bool result = _service.IsValidEmail("sipho@student.co.za");
            Assert.IsTrue(result, "A valid email address should return true.");
        }
    }
}

