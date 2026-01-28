using NUnit.Framework;
using System;
using SafeVault.Services;

namespace SafeVault.Tests
{
    /// <summary>
    /// Pruebas unitarias para validación de entrada
    /// Verifica que el validador previene correctamente SQL Injection y XSS
    /// </summary>
    [TestFixture]
    public class TestInputValidation
    {
        private InputValidator _validator;

        [SetUp]
        public void Setup()
        {
            // Se puede usar InputValidator como clase estática
        }

        #region Username Validation Tests

        [Test]
        public void TestValidUsername_ValidInput()
        {
            // Arrange
            string validUsername = "juan_perez";

            // Act & Assert
            Assert.That(InputValidator.ValidateUsername(validUsername), Is.EqualTo(validUsername));
        }

        [Test]
        public void TestValidUsername_WithNumbers()
        {
            // Arrange
            string usernameWithNumbers = "user123";

            // Act & Assert
            var result = InputValidator.ValidateUsername(usernameWithNumbers);
        }

        [Test]
        public void TestValidUsername_WithHyphens()
        {
            // Arrange
            string usernameWithHyphens = "juan-perez";

            // Act & Assert
            var result = InputValidator.ValidateUsername(usernameWithHyphens);
        }

        [Test]
        public void TestInvalidUsername_Empty()
        {
            // Arrange
            string emptyUsername = "";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => InputValidator.ValidateUsername(emptyUsername));
            Assert.That(ex.Message, Does.Contain("no puede estar vacío"));
        }

        [Test]
        public void TestInvalidUsername_TooShort()
        {
            // Arrange
            string shortUsername = "ab";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => InputValidator.ValidateUsername(shortUsername));
            Assert.That(ex.Message, Does.Contain("entre 3 y 50 caracteres"));
        }

        [Test]
        public void TestInvalidUsername_TooLong()
        {
            // Arrange
            string longUsername = new string('a', 51);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => InputValidator.ValidateUsername(longUsername));
            Assert.That(ex.Message, Does.Contain("entre 3 y 50 caracteres"));
        }

        [Test]
        public void TestInvalidUsername_WithSpecialCharacters()
        {
            // Arrange
            string usernameWithSpecialChars = "user@domain";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => InputValidator.ValidateUsername(usernameWithSpecialChars));
            Assert.That(ex.Message, Does.Contain("caracteres inválidos"));
        }

        [Test]
        public void TestInvalidUsername_WithSpaces()
        {
            // Arrange
            string usernameWithSpaces = "juan perez";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => InputValidator.ValidateUsername(usernameWithSpaces));
            Assert.That(ex.Message, Does.Contain("caracteres inválidos"));
        }

        #endregion

        #region Email Validation Tests

        [Test]
        public void TestValidEmail_ValidFormat()
        {
            // Arrange
            string validEmail = "usuario@example.com";

            // Act & Assert
            var result = InputValidator.ValidateEmail(validEmail);
        }

        [Test]
        public void TestValidEmail_WithSubdomain()
        {
            // Arrange
            string emailWithSubdomain = "user@mail.example.co.uk";

            // Act & Assert
            var result = InputValidator.ValidateEmail(emailWithSubdomain);
        }

        [Test]
        public void TestInvalidEmail_Empty()
        {
            // Arrange
            string emptyEmail = "";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => InputValidator.ValidateEmail(emptyEmail));
            Assert.That(ex.Message, Does.Contain("no puede estar vacío"));
        }

        [Test]
        public void TestInvalidEmail_MissingAt()
        {
            // Arrange
            string emailNoAt = "usuarioexample.com";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => InputValidator.ValidateEmail(emailNoAt));
            Assert.That(ex.Message, Does.Contain("formato válido"));
        }

        [Test]
        public void TestInvalidEmail_MissingDomain()
        {
            // Arrange
            string emailNoDomain = "usuario@";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => InputValidator.ValidateEmail(emailNoDomain));
            Assert.That(ex.Message, Does.Contain("formato válido"));
        }

        [Test]
        public void TestInvalidEmail_TooLong()
        {
            // Arrange
            string longEmail = "a" + new string('b', 90) + "@example.com";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => InputValidator.ValidateEmail(longEmail));
            Assert.That(ex.Message, Does.Contain("100 caracteres"));
        }

        [Test]
        public void TestInvalidEmail_WithNewline()
        {
            // Arrange
            string emailWithNewline = "usuario@example.com\nBcc: attacker@evil.com";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => InputValidator.ValidateEmail(emailWithNewline));
            Assert.That(ex.Message, Does.Contain("formato válido"));
        }

        #endregion

        #region Password Validation Tests

        [Test]
        public void TestValidPassword_StrongPassword()
        {
            // Arrange
            string strongPassword = "SecurePass123!@#";

            // Act & Assert
            Assert.That(InputValidator.ValidatePassword(strongPassword), Is.True);
        }

        [Test]
        public void TestInvalidPassword_Empty()
        {
            // Arrange
            string emptyPassword = "";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => InputValidator.ValidatePassword(emptyPassword));
            Assert.That(ex.Message, Does.Contain("no puede estar vacía"));
        }

        [Test]
        public void TestInvalidPassword_TooShort()
        {
            // Arrange
            string shortPassword = "Pass1!";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => InputValidator.ValidatePassword(shortPassword));
            Assert.That(ex.Message, Does.Contain("8 caracteres"));
        }

        [Test]
        public void TestInvalidPassword_NoUpperCase()
        {
            // Arrange
            string noUpperCase = "password123!@#";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => InputValidator.ValidatePassword(noUpperCase));
            Assert.That(ex.Message, Does.Contain("mayúscula"));
        }

        [Test]
        public void TestInvalidPassword_NoLowerCase()
        {
            // Arrange
            string noLowerCase = "PASSWORD123!@#";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => InputValidator.ValidatePassword(noLowerCase));
            Assert.That(ex.Message, Does.Contain("minúscula"));
        }

        [Test]
        public void TestInvalidPassword_NoNumbers()
        {
            // Arrange
            string noNumbers = "PasswordTest!@#";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => InputValidator.ValidatePassword(noNumbers));
            Assert.That(ex.Message, Does.Contain("número"));
        }

        [Test]
        public void TestInvalidPassword_NoSpecialCharacters()
        {
            // Arrange
            string noSpecialChars = "PasswordTest123";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => InputValidator.ValidatePassword(noSpecialChars));
            Assert.That(ex.Message, Does.Contain("carácter especial"));
        }

        #endregion

        #region Sanitization Tests

        [Test]
        public void TestSanitizeForHTML_RemovesScriptTags()
        {
            // Arrange
            string maliciousInput = "<script>alert('XSS')</script>";

            // Act
            string result = InputValidator.SanitizeForHTML(maliciousInput);

            // Assert
            Assert.That(result, Does.Not.Contain("<script>"));
            Assert.That(result, Does.Not.Contain("</script>"));
        }

        [Test]
        public void TestSanitizeForHTML_EncodesHTMLEntities()
        {
            // Arrange
            string htmlInput = "<div>Test & content</div>";

            // Act
            string result = InputValidator.SanitizeForHTML(htmlInput);

            // Assert
            Assert.That(result, Does.Contain("&lt;"));
            Assert.That(result, Does.Contain("&gt;"));
            Assert.That(result, Does.Contain("&amp;"));
        }

        [Test]
        public void TestSanitizeForSQL_EscapesQuotes()
        {
            // Arrange
            string sqlInput = "O'Reilly";

            // Act
            string result = InputValidator.SanitizeForSQL(sqlInput);

            // Assert
            Assert.That(result, Is.EqualTo("O''Reilly"));
        }

        [Test]
        public void TestSanitizeForSQL_RemovesControlCharacters()
        {
            // Arrange
            string sqlInput = "Test\x00Null";

            // Act
            string result = InputValidator.SanitizeForSQL(sqlInput);

            // Assert
            Assert.That(result, Is.EqualTo("TestNull"));
        }

        #endregion

        #region Detection Tests

        [Test]
        public void TestDetectSQLInjection_SimpleUnion()
        {
            // Arrange
            string sqlInjectionAttempt = "admin' UNION SELECT * FROM Users--";

            // Act
            bool detected = InputValidator.DetectSQLInjectionAttempt(sqlInjectionAttempt);

            // Assert
            Assert.That(detected, Is.True);
        }

        [Test]
        public void TestDetectSQLInjection_DropStatement()
        {
            // Arrange
            string sqlInjectionAttempt = "admin'; DROP TABLE Users--";

            // Act
            bool detected = InputValidator.DetectSQLInjectionAttempt(sqlInjectionAttempt);

            // Assert
            Assert.That(detected, Is.True);
        }

        [Test]
        public void TestDetectSQLInjection_OrEqualsOne()
        {
            // Arrange
            string sqlInjectionAttempt = "admin' OR '1'='1";

            // Act
            bool detected = InputValidator.DetectSQLInjectionAttempt(sqlInjectionAttempt);

            // Assert
            Assert.That(detected, Is.True);
        }

        [Test]
        public void TestDetectSQLInjection_NoAttempt()
        {
            // Arrange
            string normalInput = "admin";

            // Act
            bool detected = InputValidator.DetectSQLInjectionAttempt(normalInput);

            // Assert
            Assert.That(detected, Is.False);
        }

        [Test]
        public void TestDetectXSS_ScriptTag()
        {
            // Arrange
            string xssAttempt = "<script>alert('XSS')</script>";

            // Act
            bool detected = InputValidator.DetectXSSAttempt(xssAttempt);

            // Assert
            Assert.That(detected, Is.True);
        }

        [Test]
        public void TestDetectXSS_EventHandler()
        {
            // Arrange
            string xssAttempt = "<img src=x onerror=alert('XSS')>";

            // Act
            bool detected = InputValidator.DetectXSSAttempt(xssAttempt);

            // Assert
            Assert.That(detected, Is.True);
        }

        [Test]
        public void TestDetectXSS_JavascriptProtocol()
        {
            // Arrange
            string xssAttempt = "<a href='javascript:alert(\"XSS\")'>Click</a>";

            // Act
            bool detected = InputValidator.DetectXSSAttempt(xssAttempt);

            // Assert
            Assert.That(detected, Is.True);
        }

        [Test]
        public void TestDetectXSS_NoAttempt()
        {
            // Arrange
            string normalInput = "This is a normal text";

            // Act
            bool detected = InputValidator.DetectXSSAttempt(normalInput);

            // Assert
            Assert.That(detected, Is.False);
        }

        #endregion

        #region Additional Validation Tests

        [Test]
        public void TestIsNumeric_ValidNumber()
        {
            // Act & Assert
            Assert.That(InputValidator.IsNumeric("123456"), Is.True);
        }

        [Test]
        public void TestIsNumeric_WithLetters()
        {
            // Act & Assert
            Assert.That(InputValidator.IsNumeric("12345a"), Is.False);
        }

        [Test]
        public void TestIsAlphaNumeric_ValidAlphaNumeric()
        {
            // Act & Assert
            Assert.That(InputValidator.IsAlphaNumeric("User123"), Is.True);
        }

        [Test]
        public void TestIsAlphaNumeric_WithSpecialCharacters()
        {
            // Act & Assert
            Assert.That(InputValidator.IsAlphaNumeric("User@123"), Is.False);
        }

        [Test]
        public void TestValidateLength_ValidLength()
        {
            // Act & Assert
            Assert.That(InputValidator.ValidateLength("test", 2, 10), Is.True);
        }

        [Test]
        public void TestValidateLength_TooShort()
        {
            // Act & Assert
            Assert.That(InputValidator.ValidateLength("a", 2, 10), Is.False);
        }

        [Test]
        public void TestValidateLength_TooLong()
        {
            // Act & Assert
            Assert.That(InputValidator.ValidateLength("this is too long", 2, 10), Is.False);
        }

        #endregion
    }
}
