using Microsoft.VisualStudio.TestTools.UnitTesting;
using ULMSWinFormsApp.Logic;

namespace ULMSWinFormsAppClient.Tests
{
    [TestClass]
    public class LoginValidatorTests
    {
        private LoginValidator _validator;

        // Runs before each test — creates a fresh LoginValidator
        [TestInitialize]
        public void Setup()
        {
            _validator = new LoginValidator();
        }

        // TEST 1: Valid username and password should return true
        [TestMethod]
        public void IsValidLogin_WithCorrectCredentials_ReturnsTrue()
        {
            bool result = _validator.IsValidLogin("admin", "admin123");
            Assert.IsTrue(result, "Valid credentials should return true.");
        }

        // TEST 2: Wrong password should return false
        [TestMethod]
        public void IsValidLogin_WithWrongPassword_ReturnsFalse()
        {
            bool result = _validator.IsValidLogin("admin", "wrongpassword");
            Assert.IsFalse(result, "Wrong password should return false.");
        }

        // TEST 3: Empty username should return false
        [TestMethod]
        public void IsValidLogin_WithEmptyUsername_ReturnsFalse()
        {
            bool result = _validator.IsValidLogin("", "admin123");
            Assert.IsFalse(result, "Empty username should return false.");
        }

        // TEST 4: Empty password should return false
        [TestMethod]
        public void IsValidLogin_WithEmptyPassword_ReturnsFalse()
        {
            bool result = _validator.IsValidLogin("admin", "");
            Assert.IsFalse(result, "Empty password should return false.");
        }

        // TEST 5: SQL injection string should be detected
        [TestMethod]
        public void ContainsSqlInjection_WithSqlInput_ReturnsTrue()
        {
            bool result = _validator.ContainsSqlInjection("' OR 1=1--");
            Assert.IsTrue(result, "SQL injection pattern should be detected.");
        }
    }
}
