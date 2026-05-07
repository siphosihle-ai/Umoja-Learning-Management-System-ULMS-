using NUnit.Framework;
using ULMSWinFormsApp.Services;

namespace ULMS.Tests
{
    /// <summary>
    /// Unit tests for MarksService.
    /// Tests cover TC-008 through TC-014 from the Test Case Specification.
    /// </summary>
    [TestFixture]
    public class MarksServiceTests
    {
        private MarksService _marksService = null!;

        [SetUp]
        public void SetUp()
        {
            _marksService = new MarksService();
        }

        // ─────────────────────────────────────────────────────────────
        // TC-008: Correct average calculation
        // BUG CAUGHT: Original code: Subject1 + Subject2 + Subject3 / 3
        //             (only Subject3 was divided — operator precedence bug)
        // ─────────────────────────────────────────────────────────────

        [Test]
        [Description("TC-008: Average must be (S1 + S2 + S3) / 3. " +
                     "This test would have FAILED against the original operator precedence bug.")]
        public void CalculateResult_CorrectAverage_ReturnsExpectedAverage()
        {
            // Arrange: 60 + 70 + 80 = 210 / 3 = 70.00
            // With original bug: 60 + 70 + (80/3) = 156.67 — completely wrong
            var result = _marksService.CalculateResult("S001", "Test Student", 60, 70, 80);

            // Assert
            Assert.That(result.IsValid, Is.True);
            Assert.That(result.Average, Is.EqualTo(70.00).Within(0.01),
                "Average should be (60+70+80)/3 = 70.00");
        }

        [Test]
        [Description("TC-009: Student with average >= 50 should have PASS status.")]
        public void CalculateResult_AverageAbovePassMark_ReturnsPass()
        {
            var result = _marksService.CalculateResult("S001", "Jane Doe", 55, 60, 65);
            Assert.That(result.ResultStatus, Is.EqualTo("PASS"));
        }

        [Test]
        [Description("TC-010: Student with average below 50 should have FAIL status.")]
        public void CalculateResult_AverageBelowPassMark_ReturnsFail()
        {
            var result = _marksService.CalculateResult("S001", "John Doe", 20, 30, 40);
            Assert.That(result.ResultStatus, Is.EqualTo("FAIL"));
        }

        [Test]
        [Description("TC-011: Boundary test — average of exactly 50 should PASS.")]
        public void CalculateResult_AverageExactly50_ReturnsPass()
        {
            // 40 + 50 + 60 = 150 / 3 = 50
            var result = _marksService.CalculateResult("S002", "Border Student", 40, 50, 60);
            Assert.That(result.Average, Is.EqualTo(50.00).Within(0.01));
            Assert.That(result.ResultStatus, Is.EqualTo("PASS"));
        }

        [Test]
        [Description("TC-012: Boundary test — mark of 0 should be valid.")]
        public void IsValidMark_Zero_IsValid()
        {
            Assert.That(_marksService.IsValidMark(0), Is.True);
        }

        [Test]
        [Description("TC-013: Boundary test — mark of 100 should be valid.")]
        public void IsValidMark_OneHundred_IsValid()
        {
            Assert.That(_marksService.IsValidMark(100), Is.True);
        }

        [Test]
        [Description("TC-014: Mark above 100 should be invalid.")]
        public void IsValidMark_Above100_IsInvalid()
        {
            Assert.That(_marksService.IsValidMark(101), Is.False);
        }

        [Test]
        [Description("TC-015: Negative mark should be invalid.")]
        public void IsValidMark_Negative_IsInvalid()
        {
            Assert.That(_marksService.IsValidMark(-1), Is.False);
        }

        [Test]
        [Description("TC-016: Non-numeric input string should not parse as a valid mark.")]
        public void TryParseMark_NonNumericInput_ReturnsFalse()
        {
            bool parsed = _marksService.TryParseMark("abc", out _);
            Assert.That(parsed, Is.False);
        }

        [Test]
        [Description("TC-017: Empty student ID should produce a validation error.")]
        public void CalculateResult_EmptyStudentId_ReturnsInvalid()
        {
            var result = _marksService.CalculateResult("", "Jane", 50, 60, 70);
            Assert.That(result.IsValid, Is.False);
            Assert.That(result.Errors, Is.Not.Empty);
        }

        [Test]
        [Description("TC-018: All zero marks should produce average of 0 and FAIL status.")]
        public void CalculateResult_AllZeroMarks_ReturnsFailWithZeroAverage()
        {
            var result = _marksService.CalculateResult("S003", "Zero Student", 0, 0, 0);
            Assert.That(result.Average, Is.EqualTo(0));
            Assert.That(result.ResultStatus, Is.EqualTo("FAIL"));
        }
    }
}
