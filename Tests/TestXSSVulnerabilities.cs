using NUnit.Framework;
using System;
using SafeVault.Services;

namespace SafeVault.Tests
{
    /// <summary>
    /// Pruebas para vulnerabilidades de XSS (Cross-Site Scripting)
    /// Verifica que las técnicas de sanitización previenen inyecciones de scripts maliciosos
    /// </summary>
    [TestFixture]
    public class TestXSSVulnerabilities
    {
        [SetUp]
        public void Setup()
        {
            // Inicialización si es necesaria
        }

        #region XSS Detection Tests

        [Test]
        public void TestDetectXSS_SimpleScriptTag()
        {
            // Arrange
            string xssInput = "<script>alert('XSS')</script>";

            // Act
            bool isDetected = InputValidator.DetectXSSAttempt(xssInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar <script> tag");
        }

        [Test]
        public void TestDetectXSS_ScriptTagWithCapitalLetters()
        {
            // Arrange
            string xssInput = "<SCRIPT>alert('XSS')</SCRIPT>";

            // Act
            bool isDetected = InputValidator.DetectXSSAttempt(xssInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar <SCRIPT> tag (mayúsculas)");
        }

        [Test]
        public void TestDetectXSS_ScriptWithSpaces()
        {
            // Arrange
            string xssInput = "< script >alert('XSS')< /script >";

            // Act
            bool isDetected = InputValidator.DetectXSSAttempt(xssInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar <script> con espacios");
        }

        [Test]
        public void TestDetectXSS_OnErrorEventHandler()
        {
            // Arrange
            string xssInput = "<img src=x onerror=alert('XSS')>";

            // Act
            bool isDetected = InputValidator.DetectXSSAttempt(xssInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar onerror event handler");
        }

        [Test]
        public void TestDetectXSS_OnLoadEventHandler()
        {
            // Arrange
            string xssInput = "<body onload=alert('XSS')>";

            // Act
            bool isDetected = InputValidator.DetectXSSAttempt(xssInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar onload event handler");
        }

        [Test]
        public void TestDetectXSS_OnClickEventHandler()
        {
            // Arrange
            string xssInput = "<button onclick=alert('XSS')>Click me</button>";

            // Act
            bool isDetected = InputValidator.DetectXSSAttempt(xssInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar onclick event handler");
        }

        [Test]
        public void TestDetectXSS_JavascriptProtocolURL()
        {
            // Arrange
            string xssInput = "<a href='javascript:alert(\"XSS\")'>Click</a>";

            // Act
            bool isDetected = InputValidator.DetectXSSAttempt(xssInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar javascript: protocol");
        }

        [Test]
        public void TestDetectXSS_IframeTag()
        {
            // Arrange
            string xssInput = "<iframe src='http://evil.com/malicious'></iframe>";

            // Act
            bool isDetected = InputValidator.DetectXSSAttempt(xssInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar <iframe>");
        }

        [Test]
        public void TestDetectXSS_ObjectTag()
        {
            // Arrange
            string xssInput = "<object data='http://evil.com/malicious'></object>";

            // Act
            bool isDetected = InputValidator.DetectXSSAttempt(xssInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar <object>");
        }

        [Test]
        public void TestDetectXSS_EmbedTag()
        {
            // Arrange
            string xssInput = "<embed src='http://evil.com/malicious'>";

            // Act
            bool isDetected = InputValidator.DetectXSSAttempt(xssInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar <embed>");
        }

        [Test]
        public void TestDetectXSS_AppletTag()
        {
            // Arrange
            string xssInput = "<applet code='Malicious'></applet>";

            // Act
            bool isDetected = InputValidator.DetectXSSAttempt(xssInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar <applet>");
        }

        [Test]
        public void TestDetectXSS_StyleTag()
        {
            // Arrange
            string xssInput = "<style>body{background:url('javascript:alert(\"XSS\")')}</style>";

            // Act
            bool isDetected = InputValidator.DetectXSSAttempt(xssInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar <style>");
        }

        [Test]
        public void TestDetectXSS_MetaTag()
        {
            // Arrange
            string xssInput = "<meta http-equiv='refresh' content='0;url=javascript:alert(\"XSS\")'>";

            // Act
            bool isDetected = InputValidator.DetectXSSAttempt(xssInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar <meta>");
        }

        [Test]
        public void TestDetectXSS_ValidInput()
        {
            // Arrange - Texto normal sin intentos de XSS
            string validInput = "This is a normal user comment";

            // Act
            bool isDetected = InputValidator.DetectXSSAttempt(validInput);

            // Assert
            Assert.That(isDetected, Is.False, "No debería detectar XSS en texto normal");
        }

        [Test]
        public void TestDetectXSS_EmptyString()
        {
            // Arrange
            string emptyInput = "";

            // Act
            bool isDetected = InputValidator.DetectXSSAttempt(emptyInput);

            // Assert
            Assert.That(isDetected, Is.False, "No debería detectar XSS en string vacío");
        }

        #endregion

        #region HTML Sanitization Tests

        [Test]
        public void TestSanitizeForHTML_EncodesLessThan()
        {
            // Arrange
            string input = "<";

            // Act
            string result = InputValidator.SanitizeForHTML(input);

            // Assert
            Assert.That(result, Does.Contain("&lt;"));
        }

        [Test]
        public void TestSanitizeForHTML_EncodesGreaterThan()
        {
            // Arrange
            string input = ">";

            // Act
            string result = InputValidator.SanitizeForHTML(input);

            // Assert
            Assert.That(result, Does.Contain("&gt;"));
        }

        [Test]
        public void TestSanitizeForHTML_EncodesAmpersand()
        {
            // Arrange
            string input = "&";

            // Act
            string result = InputValidator.SanitizeForHTML(input);

            // Assert
            Assert.That(result, Does.Contain("&amp;"));
        }

        [Test]
        public void TestSanitizeForHTML_EncodesQuote()
        {
            // Arrange
            string input = "\"";

            // Act
            string result = InputValidator.SanitizeForHTML(input);

            // Assert
            Assert.That(result, Does.Contain("&quot;"));
        }

        [Test]
        public void TestSanitizeForHTML_EncodesApostrophe()
        {
            // Arrange
            string input = "'";

            // Act
            string result = InputValidator.SanitizeForHTML(input);

            // Assert
            Assert.That(result, Does.Contain("&#39;"));
        }

        [Test]
        public void TestSanitizeForHTML_CompleteScriptTagEncoding()
        {
            // Arrange
            string input = "<script>alert('XSS')</script>";

            // Act
            string result = InputValidator.SanitizeForHTML(input);

            // Assert
            Assert.That(result, Does.Not.Contain("<"));
            Assert.That(result, Does.Not.Contain(">"));
            Assert.That(result, Does.Contain("&lt;"));
            Assert.That(result, Does.Contain("&gt;"));
        }

        [Test]
        public void TestSanitizeForHTML_PreservesNormalText()
        {
            // Arrange
            string input = "Hello, World!";

            // Act
            string result = InputValidator.SanitizeForHTML(input);

            // Assert
            Assert.That(result, Is.EqualTo("Hello, World!"));
        }

        [Test]
        public void TestSanitizeForHTML_NullInput()
        {
            // Arrange
            string input = null;

            // Act
            string result = InputValidator.SanitizeForHTML(input);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public void TestSanitizeForHTML_EmptyString()
        {
            // Arrange
            string input = "";

            // Act
            string result = InputValidator.SanitizeForHTML(input);

            // Assert
            Assert.That(result, Is.EqualTo(""));
        }

        #endregion

        #region XSS Attack Scenarios

        [Test]
        public void TestXSSScenario1_CommentInjection()
        {
            // Scenario: Usuario intenta inyectar script en un comentario
            string userComment = "Nice article! <script>alert('hacked')</script>";

            // El validador debería detectar el intento
            bool isDetected = InputValidator.DetectXSSAttempt(userComment);
            Assert.That(isDetected, Is.True);

            // Si pasara (cosa que no debería), la sanitización lo codificaría
            string sanitized = InputValidator.SanitizeForHTML(userComment);
            Assert.That(sanitized, Does.Not.Contain("<script>"));
        }

        [Test]
        public void TestXSSScenario2_FormInput()
        {
            // Scenario: Usuario intenta inyectar evento en un campo de formulario
            string userInput = "\" onclick=\"alert('XSS')";

            // Detectar intento
            bool isDetected = InputValidator.DetectXSSAttempt(userInput);
            Assert.That(isDetected, Is.True);

            // Sanitizar
            string sanitized = InputValidator.SanitizeForHTML(userInput);
            Assert.That(sanitized, Does.Contain("&quot;"));
        }

        [Test]
        public void TestXSSScenario3_ImageTagExploit()
        {
            // Scenario: Usuario intenta usar imagen rota con onerror
            string maliciousImage = "<img src=x onerror=\"alert('XSS')\">";

            bool isDetected = InputValidator.DetectXSSAttempt(maliciousImage);
            Assert.That(isDetected, Is.True);
        }

        [Test]
        public void TestXSSScenario4_URLBasedAttack()
        {
            // Scenario: Usuario intenta inyectar javascript: URL
            string maliciousURL = "javascript:alert('XSS')";

            bool isDetected = InputValidator.DetectXSSAttempt(maliciousURL);
            Assert.That(isDetected, Is.True);
        }

        [Test]
        public void TestXSSScenario5_StoredXSS()
        {
            // Scenario: Simulación de XSS almacenado
            // 1. Usuario malicioso almacena payload malicioso
            string maliciousPayload = "<iframe src='http://evil.com'></iframe>";
            
            // 2. Debería ser detectado
            bool isDetected = InputValidator.DetectXSSAttempt(maliciousPayload);
            Assert.That(isDetected, Is.True);

            // 3. Si se sanitiza antes de almacenar, es inofensivo
            string sanitized = InputValidator.SanitizeForHTML(maliciousPayload);
            Assert.That(sanitized, Does.Not.Contain("<iframe"));
        }

        #endregion

        #region Common XSS Attack Patterns

        [TestCase("<script>alert('XSS')</script>")]
        [TestCase("<img src=x onerror=alert('XSS')>")]
        [TestCase("<svg/onload=alert('XSS')>")]
        [TestCase("<body onload=alert('XSS')>")]
        [TestCase("<input onfocus=alert('XSS') autofocus>")]
        [TestCase("<marquee onstart=alert('XSS')>")]
        [TestCase("<details open ontoggle=alert('XSS')>")]
        [TestCase("<iframe src=javascript:alert('XSS')>")]
        [TestCase("javascript:alert('XSS')")]
        [TestCase("<style>@import'http://evil.com/xss.css';</style>")]
        public void TestDetectXSS_CommonPatterns(string maliciousInput)
        {
            // Act
            bool isDetected = InputValidator.DetectXSSAttempt(maliciousInput);

            // Assert
            Assert.That(isDetected, Is.True, $"Debería detectar patrón XSS: {maliciousInput}");
        }

        #endregion

        #region Defense in Depth

        [Test]
        public void TestDefenseInDepth_ValidateAndSanitize()
        {
            // Arrange
            string userInput = "<script>alert('XSS')</script>";

            // Act - Defensa en capas
            bool xssDetected = InputValidator.DetectXSSAttempt(userInput);
            string sanitized = InputValidator.SanitizeForHTML(userInput);

            // Assert
            Assert.That(xssDetected, Is.True, "Primera línea de defensa: detección");
            Assert.That(sanitized, Does.Not.Contain("<script>"), "Segunda línea: sanitización");
        }

        [Test]
        public void TestDefenseInDepth_OutputEncoding()
        {
            // Arrange
            string userInput = "User input with <tags>";

            // Act
            string sanitized = InputValidator.SanitizeForHTML(userInput);

            // Assert
            // Output encoding hace que los caracteres especiales sean inofensivos
            Assert.That(sanitized, Does.Not.Contain("<tags>"));
            Assert.That(sanitized, Does.Contain("&lt;"));
            Assert.That(sanitized, Does.Contain("&gt;"));
        }

        #endregion
    }
}
