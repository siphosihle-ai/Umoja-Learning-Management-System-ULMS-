using NUnit.Framework;
using ULMSWinFormsApp.Services;

namespace ULMS.Tests
{
    /// <summary>
    /// Unit tests for EnrollmentService.
    /// </summary>
    [TestFixture]
    public class EnrollmentServiceTests
    {
        private EnrollmentService _enrollmentService = null!;

        [SetUp]
        public void SetUp()
        {
            // Fresh instance per test to avoid state leakage
            _enrollmentService = new EnrollmentService();
        }

        [Test]
        [Description("TC-019: Valid enrollment with all required fields should succeed.")]
        public void Enroll_ValidData_ReturnsSuccess()
        {
            var result = _enrollmentService.Enroll("S001", "Alice Dlamini", "Programming 1", "Semester 1");
            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Enrollment, Is.Not.Null);
        }

        [Test]
        [Description("TC-020: Duplicate enrollment for same student, course, semester must be rejected. " +
                     "This test would have PASSED the original faulty code (bug not detected).")]
        public void Enroll_DuplicateEnrollment_ReturnsFail()
        {
            // Enroll once
            _enrollmentService.Enroll("S001", "Alice Dlamini", "Programming 1", "Semester 1");

            // Try to enroll again — same student, same course, same semester
            var result = _enrollmentService.Enroll("S001", "Alice Dlamini", "Programming 1", "Semester 1");

            Assert.That(result.IsSuccess, Is.False,
                "Duplicate enrollment must be rejected.");
        }

        [Test]
        [Description("TC-021: Same student can enroll in a different course (not a duplicate).")]
        public void Enroll_SameStudentDifferentCourse_ReturnsSuccess()
        {
            _enrollmentService.Enroll("S001", "Alice Dlamini", "Programming 1", "Semester 1");
            var result = _enrollmentService.Enroll("S001", "Alice Dlamini", "Database Systems", "Semester 1");
            Assert.That(result.IsSuccess, Is.True);
        }

        [Test]
        [Description("TC-022: Empty Student ID must be rejected.")]
        public void Enroll_EmptyStudentId_ReturnsFail()
        {
            var result = _enrollmentService.Enroll("", "Alice", "Programming 1", "Semester 1");
            Assert.That(result.IsSuccess, Is.False);
        }

        [Test]
        [Description("TC-023: No course selected must be rejected.")]
        public void Enroll_EmptyCourse_ReturnsFail()
        {
            var result = _enrollmentService.Enroll("S001", "Alice", "", "Semester 1");
            Assert.That(result.IsSuccess, Is.False);
        }

        [Test]
        [Description("TC-024: No semester selected must be rejected.")]
        public void Enroll_EmptySemester_ReturnsFail()
        {
            var result = _enrollmentService.Enroll("S001", "Alice", "Programming 1", "");
            Assert.That(result.IsSuccess, Is.False);
        }
    }

    /// <summary>
    /// Unit tests for StudentService.
    /// </summary>
    [TestFixture]
    public class StudentServiceTests
    {
        private StudentService _studentService = null!;

        [SetUp]
        public void SetUp()
        {
            _studentService = new StudentService();
        }

        [Test]
        [Description("TC-025: Valid student data should register successfully.")]
        public void RegisterStudent_ValidData_ReturnsSuccess()
        {
            var result = _studentService.RegisterStudent("S001", "Thabo Nkosi", "thabo@mail.com", "22", "Software Engineering");
            Assert.That(result.IsValid, Is.True);
            Assert.That(result.Student, Is.Not.Null);
            Assert.That(result.Student!.Age, Is.EqualTo(22));
        }

        [Test]
        [Description("TC-026: Non-numeric age input must be rejected. " +
                     "Original code used int.Parse which would throw an unhandled exception.")]
        public void RegisterStudent_NonNumericAge_ReturnsInvalid()
        {
            var result = _studentService.RegisterStudent("S001", "Thabo", "thabo@mail.com", "twenty", "Software Engineering");
            Assert.That(result.IsValid, Is.False);
            Assert.That(result.Errors, Has.Some.Contains("Age"));
        }

        [Test]
        [Description("TC-027: Age below 16 should be rejected.")]
        public void RegisterStudent_AgeBelowMinimum_ReturnsInvalid()
        {
            var result = _studentService.RegisterStudent("S001", "Young", "y@mail.com", "15", "IT");
            Assert.That(result.IsValid, Is.False);
        }

        [Test]
        [Description("TC-028: Email without @ symbol should be rejected.")]
        public void RegisterStudent_InvalidEmail_ReturnsInvalid()
        {
            var result = _studentService.RegisterStudent("S001", "Thabo", "notanemail", "22", "IT");
            Assert.That(result.IsValid, Is.False);
            Assert.That(result.Errors, Has.Some.Contains("email"));
        }

        [Test]
        [Description("TC-029: Empty Student ID must be rejected.")]
        public void RegisterStudent_EmptyStudentId_ReturnsInvalid()
        {
            var result = _studentService.RegisterStudent("", "Thabo", "t@mail.com", "22", "IT");
            Assert.That(result.IsValid, Is.False);
        }

        [Test]
        [Description("TC-030: Empty programme must be rejected.")]
        public void RegisterStudent_EmptyProgramme_ReturnsInvalid()
        {
            var result = _studentService.RegisterStudent("S001", "Thabo", "t@mail.com", "22", "");
            Assert.That(result.IsValid, Is.False);
        }
    }
}
