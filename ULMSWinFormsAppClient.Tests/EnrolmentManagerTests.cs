using Microsoft.VisualStudio.TestTools.UnitTesting;
using ULMSWinFormsApp.Logic;

namespace ULMSWinFormsAppClient.Tests
{
    [TestClass]
    public class EnrolmentManagerTests
    {
        private EnrolmentManager _manager = null!;

        [TestInitialize]
        public void Setup()
        {
            _manager = new EnrolmentManager(); // Fresh manager for every test
        }

        // TEST 1: New enrolment should succeed
        [TestMethod]
        public void Enrol_NewStudentNewCourse_ReturnsTrue()
        {
            bool result = _manager.Enrol(1001, "SDT621");
            Assert.IsTrue(result, "Enrolling a new student should return true.");
        }

        // TEST 2: Duplicate enrolment should fail
        [TestMethod]
        public void Enrol_SameStudentSameCourse_ReturnsFalse()
        {
            _manager.Enrol(1001, "SDT621");          // first enrolment
            bool result = _manager.Enrol(1001, "SDT621"); // duplicate
            Assert.IsFalse(result, "Duplicate enrolment should return false.");
        }

        // TEST 3: Same student, different course should succeed
        [TestMethod]
        public void Enrol_SameStudentDifferentCourse_ReturnsTrue()
        {
            _manager.Enrol(1001, "SDT621");
            bool result = _manager.Enrol(1001, "PRG521");
            Assert.IsTrue(result, "Enrolling same student in a different course should succeed.");
        }

        // TEST 4: Count increments correctly
        [TestMethod]
        public void Enrol_ThreeStudents_CountIsThree()
        {
            _manager.Enrol(1001, "SDT621");
            _manager.Enrol(1002, "SDT621");
            _manager.Enrol(1003, "SDT621");
            Assert.AreEqual(3, _manager.GetEnrolmentCount(), "Three enrolments should give count of 3.");
        }

        // TEST 5: Empty course code should fail
        [TestMethod]
        public void Enrol_EmptyCourseCode_ReturnsFalse()
        {
            bool result = _manager.Enrol(1001, "");
            Assert.IsFalse(result, "Enrolment with empty course code should fail.");
        }
    }
}

