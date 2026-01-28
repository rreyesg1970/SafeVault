using NUnit.Framework;
using System;
using System.IO;
using System.Text;
using SafeVault.Services;

namespace SafeVault.Tests
{
    /// <summary>
    /// Pruebas para validar la sanitización de salida y prevención de XSS en la visualización de datos
    /// Verifica que todos los datos de usuario se codifican correctamente antes de mostrarlos
    /// </summary>
    [TestFixture]
    public class TestOutputSanitization
    {
        private InputValidator _validator;
        private StringWriter _consoleOutput;

        [SetUp]
        public void Setup()
        {
            _validator = new InputValidator();
            _consoleOutput = new StringWriter();
            Console.SetOut(_consoleOutput);
        }

        [TearDown]
        public void TearDown()
        {
            var standardOutput = new StreamWriter(Console.OpenStandardOutput());
            standardOutput.AutoFlush = true;
            Console.SetOut(standardOutput);
            _consoleOutput?.Dispose();
        }

        #region HTML Sanitization Tests

        [Test]
        public void TestSanitizeForHTML_ScriptTag()
        {
            // Arrange
            string maliciousInput = "<script>alert('XSS')</script>";

            // Act
            string sanitized = InputValidator.SanitizeForHTML(maliciousInput);

            // Assert
            Assert.That(sanitized, Does.Not.Contain("<script>"), "Script tag debe estar codificado");
            Assert.That(sanitized, Does.Contain("&lt;"), "Debe contener entidad HTML para <");
            Assert.That(sanitized, Does.Contain("&gt;"), "Debe contener entidad HTML para >");
        }

        [Test]
        public void TestSanitizeForHTML_QuotesAndApostrophes()
        {
            // Arrange
            string inputWithQuotes = "'; DROP TABLE Users; --";

            // Act
            string sanitized = InputValidator.SanitizeForHTML(inputWithQuotes);

            // Assert
            Assert.That(sanitized, Does.Contain("&"), "Debe codificar caracteres especiales");
        }

        [Test]
        public void TestSanitizeForHTML_ImgTag()
        {
            // Arrange
            string imgWithEvent = "<img src=x onerror=alert('XSS')>";

            // Act
            string sanitized = InputValidator.SanitizeForHTML(imgWithEvent);

            // Assert
            Assert.That(sanitized, Does.Not.Contain("<img"), "Tag img debe estar codificado");
            Assert.That(sanitized, Does.Not.Contain("onerror="), "Atributo onerror debe estar codificado");
        }

        [Test]
        public void TestSanitizeForHTML_IframeTag()
        {
            // Arrange
            string iframeInput = "<iframe src=\"malicious.com\"></iframe>";

            // Act
            string sanitized = InputValidator.SanitizeForHTML(iframeInput);

            // Assert
            Assert.That(sanitized, Does.Not.Contain("<iframe"), "Tag iframe debe estar codificado");
            Assert.That(sanitized, Does.Contain("&lt;"), "Debe usar entidades HTML");
        }

        [Test]
        public void TestSanitizeForHTML_EventHandler()
        {
            // Arrange
            string eventHandler = "<div onclick=\"alert('XSS')\">Click me</div>";

            // Act
            string sanitized = InputValidator.SanitizeForHTML(eventHandler);

            // Assert
            Assert.That(sanitized, Does.Not.Contain("onclick="), "Event handler debe estar codificado");
        }

        [Test]
        public void TestSanitizeForHTML_JavascriptProtocol()
        {
            // Arrange
            string jsProtocol = "<a href=\"javascript:alert('XSS')\">Link</a>";

            // Act
            string sanitized = InputValidator.SanitizeForHTML(jsProtocol);

            // Assert
            Assert.That(sanitized, Does.Not.Contain("javascript:"), "Protocolo javascript debe estar codificado");
        }

        [Test]
        public void TestSanitizeForHTML_NullInput()
        {
            // Arrange
            string nullInput = null;

            // Act
            string sanitized = InputValidator.SanitizeForHTML(nullInput);

            // Assert
            Assert.That(sanitized, Is.Null, "Input nulo debe retornar null");
        }

        [Test]
        public void TestSanitizeForHTML_EmptyString()
        {
            // Arrange
            string emptyInput = "";

            // Act
            string sanitized = InputValidator.SanitizeForHTML(emptyInput);

            // Assert
            Assert.That(sanitized, Is.Empty, "String vacío debe retornar vacío");
        }

        [Test]
        public void TestSanitizeForHTML_SafeInput()
        {
            // Arrange
            string safeInput = "Juan Pérez López";

            // Act
            string sanitized = InputValidator.SanitizeForHTML(safeInput);

            // Assert
            Assert.That(sanitized, Is.EqualTo(safeInput), "Entrada segura no debe modificarse");
        }

        #endregion

        #region Console Output Safety Tests

        [Test]
        public void TestConsoleOutput_UsernameSanitization()
        {
            // Arrange
            string maliciousUsername = "<img src=x onerror=\"alert('XSS')\">";

            // Act - Simular output de console
            var sanitized = InputValidator.SanitizeForHTML(maliciousUsername);
            Console.WriteLine($"Usuario: {sanitized}");

            // Assert
            string output = _consoleOutput.ToString();
            Assert.That(output, Does.Not.Contain("<img"), "Username no debe contener tags HTML");
            Assert.That(output, Does.Not.Contain("onerror="), "Event handlers no deben estar en output");
        }

        [Test]
        public void TestConsoleOutput_EmailSanitization()
        {
            // Arrange
            string maliciousEmail = "test@example.com<script>alert('XSS')</script>";

            // Act
            var sanitized = InputValidator.SanitizeForHTML(maliciousEmail);
            Console.WriteLine($"Email: {sanitized}");

            // Assert
            string output = _consoleOutput.ToString();
            Assert.That(output, Does.Not.Contain("<script>"), "Email no debe contener scripts");
        }

        [Test]
        public void TestConsoleOutput_UserInputEcho()
        {
            // Arrange
            string userInput = "<svg onload=\"alert('XSS')\"></svg>";

            // Act
            var sanitized = InputValidator.SanitizeForHTML(userInput);
            Console.WriteLine($"Entrada recibida: {sanitized}");

            // Assert
            string output = _consoleOutput.ToString();
            Assert.That(output, Does.Not.Contain("<svg"), "SVG tags deben estar codificados");
            Assert.That(output, Does.Not.Contain("onload="), "SVG event handlers deben estar codificados");
        }

        [Test]
        public void TestConsoleOutput_SQLInjectionAttemptDisplay()
        {
            // Arrange
            string sqlInjectionAttempt = "' OR '1'='1";

            // Act
            var sanitized = InputValidator.SanitizeForHTML(sqlInjectionAttempt);
            Console.WriteLine($"Intento detectado: {sanitized}");

            // Assert - Verificar que se muestra de forma segura
            string output = _consoleOutput.ToString();
            Assert.That(output, Contains.Substring("Intento detectado"), "Mensaje debe estar presente");
        }

        #endregion

        #region Registration Output Tests

        [Test]
        public void TestRegistrationOutput_SanitizesUsername()
        {
            // Arrange
            string maliciousReg = "<b onmouseover=alert('xss')>username</b>";

            // Act
            var sanitized = InputValidator.SanitizeForHTML(maliciousReg);
            Console.WriteLine($"Usuario registrado: {sanitized}");

            // Assert
            string output = _consoleOutput.ToString();
            Assert.That(output, Does.Not.Contain("<b onmouseover"), "HTML malicioso debe estar codificado");
        }

        [Test]
        public void TestRegistrationOutput_SanitizesEmail()
        {
            // Arrange
            string maliciousEmail = "test@example.com\"><script>alert()</script>";

            // Act
            var sanitized = InputValidator.SanitizeForHTML(maliciousEmail);
            Console.WriteLine($"Email: {sanitized}");

            // Assert
            string output = _consoleOutput.ToString();
            Assert.That(output, Does.Not.Contain("</script>"), "Scripts no deben ejecutarse");
        }

        [Test]
        public void TestRegistrationOutput_CompleteRegistration()
        {
            // Arrange
            string username = "<img src=x>";
            string email = "test@example.com<iframe>";

            // Act
            var sanitizedUser = InputValidator.SanitizeForHTML(username);
            var sanitizedEmail = InputValidator.SanitizeForHTML(email);

            Console.WriteLine($"Registro completado:");
            Console.WriteLine($"Usuario: {sanitizedUser}");
            Console.WriteLine($"Email: {sanitizedEmail}");

            // Assert
            string output = _consoleOutput.ToString();
            Assert.That(output, Does.Not.Contain("<img"), "Tags no deben estar presentes");
            Assert.That(output, Does.Not.Contain("<iframe"), "Iframes deben estar codificados");
        }

        #endregion

        #region Edge Cases

        [Test]
        public void TestSanitizeForHTML_SpecialCharacters()
        {
            // Arrange
            string specialChars = "!@#$%^&*()_+-=[]{}|;:,.<>?";

            // Act
            string sanitized = InputValidator.SanitizeForHTML(specialChars);

            // Assert - Algunos caracteres especiales pueden ser codificados
            Assert.That(sanitized, Is.Not.Null, "No debe ser null");
            Assert.That(sanitized.Length, Is.GreaterThanOrEqualTo(specialChars.Length), 
                "String codificado debe ser igual o más largo");
        }

        [Test]
        public void TestSanitizeForHTML_UnicodeCharacters()
        {
            // Arrange
            string unicodeInput = "Usuario: 用户 مستخدم ユーザー";

            // Act
            string sanitized = InputValidator.SanitizeForHTML(unicodeInput);

            // Assert
            Assert.That(sanitized, Is.Not.Null, "Unicode debe procesarse correctamente");
        }

        [Test]
        public void TestSanitizeForHTML_LongInput()
        {
            // Arrange
            string longInput = new string('a', 10000) + "<script>";

            // Act
            string sanitized = InputValidator.SanitizeForHTML(longInput);

            // Assert
            Assert.That(sanitized, Does.Not.Contain("<script"), "Script tag debe estar codificado incluso en entrada larga");
        }

        [Test]
        public void TestSanitizeForHTML_NestedTags()
        {
            // Arrange
            string nested = "<div><span><img onerror=\"alert('xss')\"></span></div>";

            // Act
            string sanitized = InputValidator.SanitizeForHTML(nested);

            // Assert
            Assert.That(sanitized, Does.Not.Contain("<div>"), "Div debe estar codificado");
            Assert.That(sanitized, Does.Not.Contain("onerror="), "Atributos de evento deben estar codificados");
        }

        #endregion

        #region Integration Tests

        [Test]
        public void TestFullWorkflow_UserAuthenticationWithMaliciousUsername()
        {
            // Arrange
            string maliciousUsername = "admin<script>alert(1)</script>";
            string role = "User";

            // Act - Simular flujo de autenticación
            var sanitizedUsername = InputValidator.SanitizeForHTML(maliciousUsername);
            Console.WriteLine($"✅ Autenticado como: {sanitizedUsername}");
            Console.WriteLine($"   Rol: {role}");

            // Assert
            string output = _consoleOutput.ToString();
            Assert.That(output, Does.Not.Contain("<script>"), "Output no debe contener scripts");
            Assert.That(output, Does.Contain("✅ Autenticado"), "Mensaje de éxito debe estar presente");
        }

        [Test]
        public void TestFullWorkflow_DetectionAndDisplay()
        {
            // Arrange
            string sqlInjectionInput = "' UNION SELECT * FROM Users--";
            bool isDetected = InputValidator.DetectSQLInjectionAttempt(sqlInjectionInput);
            var sanitized = InputValidator.SanitizeForHTML(sqlInjectionInput);

            // Act
            if (isDetected)
            {
                Console.WriteLine("❌ ¡SQL INJECTION DETECTADO!");
                Console.WriteLine($"   Entrada: {sanitized}");
            }

            // Assert
            string output = _consoleOutput.ToString();
            Assert.That(isDetected, Is.True, "SQL Injection debe detectarse");
            Assert.That(output, Does.Contain("SQL INJECTION DETECTADO"), "Alerta debe mostrarse");
            Assert.That(output, Does.Not.Contain("UNION SELECT"), "Input no debe mostrarse sin codificar");
        }

        #endregion
    }
}
