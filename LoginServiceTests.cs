using NUnit.Framework;
using ULMSWinFormsApp.Services;

namespace ULMS.Tests
{
    /// <summary>
    /// Unit tests for LoginService.
    /// Tests cover TC-001 through TC-003 from the Test Case Specification.
    /// </summary>
    [TestFixture]
    public class LoginServiceTests
    {
        private LoginService _loginService = null!;

        [SetUp]
        public void SetUp()
        {
            _loginService = new LoginService();
        }

        // ─────────────────────────────────────────────────────────────
        // TC-001: Valid credentials — should succeed
        // ─────────────────────────────────────────────────────────────

        [Test]
        [Description("TC-001: Valid username and password should return a successful login result.")]
        public void Authenticate_ValidCredentials_ReturnsSuccess()
        {
            // Arrange
            string username = "admin";
            string password = "1234";

            // Act
            LoginResult result = _loginService.Authenticate(username, password);

            // Assert
            Assert.That(result.IsSuccess, Is.True, "Login should succeed with correct credentials.");
        }

        // ─────────────────────────────────────────────────────────────
        // TC-002: Wrong password — should fail
        // BUG CAUGHT: Original || logic would let this PASS (wrong)
        // ─────────────────────────────────────────────────────────────

        [Test]
        [Description("TC-002: Correct username with wrong password must fail. " +
                     "This test would have FAILED against the original OR (||) bug.")]
        public void Authenticate_CorrectUsernameWrongPassword_ReturnsFail()
        {
            // Arrange
            string username = "admin";
            string password = "wrongpassword";

            // Act
            LoginResult result = _loginService.Authenticate(username, password);

            // Assert
            Assert.That(result.IsSuccess, Is.False,
                "Login must fail when password is incorrect, even if username is correct.");
        }

        // ─────────────────────────────────────────────────────────────
        // TC-003: Wrong username, correct password — should fail
        // BUG CAUGHT: Original || logic would let this PASS (wrong)
        // ─────────────────────────────────────────────────────────────

        [Test]
        [Description("TC-003: Wrong username with correct password must fail. " +
                     "This test would have FAILED against the original OR (||) bug.")]
        public void Authenticate_WrongUsernameCorrectPassword_ReturnsFail()
        {
            // Arrange
            string username = "hacker";
            string password = "1234";

            // Act
            LoginResult result = _loginService.Authenticate(username, password);

            // Assert
            Assert.That(result.IsSuccess, Is.False,
                "Login must fail when username is incorrect, even if password is correct.");
        }

        [Test]
        [Description("TC-004: Empty username should return validation failure message.")]
        public void Authenticate_EmptyUsername_ReturnsFail()
        {
            LoginResult result = _loginService.Authenticate("", "1234");
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Message, Does.Contain("Username"));
        }

        [Test]
        [Description("TC-005: Empty password should return validation failure message.")]
        public void Authenticate_EmptyPassword_ReturnsFail()
        {
            LoginResult result = _loginService.Authenticate("admin", "");
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Message, Does.Contain("Password"));
        }

        [Test]
        [Description("TC-006: Both fields empty should return validation failure.")]
        public void Authenticate_BothEmpty_ReturnsFail()
        {
            LoginResult result = _loginService.Authenticate("", "");
            Assert.That(result.IsSuccess, Is.False);
        }

        [Test]
        [Description("TC-007: Credentials are case-sensitive — 'Admin' is not 'admin'.")]
        public void Authenticate_CaseSensitiveUsername_ReturnsFail()
        {
            LoginResult result = _loginService.Authenticate("Admin", "1234");
            Assert.That(result.IsSuccess, Is.False,
                "Login must be case-sensitive. 'Admin' should not match 'admin'.");
        }
    }
}
