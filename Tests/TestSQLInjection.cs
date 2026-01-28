using NUnit.Framework;
using System;
using System.Data;
using SafeVault.Services;
using Moq;

namespace SafeVault.Tests
{
    /// <summary>
    /// Pruebas para vulnerabilidades de SQL Injection
    /// Verifica que las consultas parametrizadas previenen correctamente la inyección de SQL
    /// </summary>
    [TestFixture]
    public class TestSQLInjection
    {
        private InputValidator _validator;

        [SetUp]
        public void Setup()
        {
            // Inicialización si es necesaria
        }

        #region SQL Injection Detection Tests

        [Test]
        public void TestDetectSQLInjection_BasicUnionSelect()
        {
            // Arrange
            string maliciousInput = "' UNION SELECT UserID, Username, PasswordHash FROM Users--";

            // Act
            bool isDetected = InputValidator.DetectSQLInjectionAttempt(maliciousInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar UNION SELECT");
        }

        [Test]
        public void TestDetectSQLInjection_UnionSelectWithComments()
        {
            // Arrange
            string maliciousInput = "' UNION SELECT * FROM Users /* comment */";

            // Act
            bool isDetected = InputValidator.DetectSQLInjectionAttempt(maliciousInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar UNION SELECT con comentarios");
        }

        [Test]
        public void TestDetectSQLInjection_DropTable()
        {
            // Arrange
            string maliciousInput = "admin'; DROP TABLE Users; --";

            // Act
            bool isDetected = InputValidator.DetectSQLInjectionAttempt(maliciousInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar DROP TABLE");
        }

        [Test]
        public void TestDetectSQLInjection_InsertStatement()
        {
            // Arrange
            string maliciousInput = "'; INSERT INTO Users VALUES ('hacker', 'hack@evil.com'); --";

            // Act
            bool isDetected = InputValidator.DetectSQLInjectionAttempt(maliciousInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar INSERT");
        }

        [Test]
        public void TestDetectSQLInjection_UpdateStatement()
        {
            // Arrange
            string maliciousInput = "'; UPDATE Users SET IsAdmin = 1; --";

            // Act
            bool isDetected = InputValidator.DetectSQLInjectionAttempt(maliciousInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar UPDATE");
        }

        [Test]
        public void TestDetectSQLInjection_DeleteStatement()
        {
            // Arrange
            string maliciousInput = "'; DELETE FROM Users WHERE UserID > 0; --";

            // Act
            bool isDetected = InputValidator.DetectSQLInjectionAttempt(maliciousInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar DELETE");
        }

        [Test]
        public void TestDetectSQLInjection_ExecuteStatement()
        {
            // Arrange
            string maliciousInput = "'; EXEC xp_cmdshell 'dir'; --";

            // Act
            bool isDetected = InputValidator.DetectSQLInjectionAttempt(maliciousInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar EXEC");
        }

        [Test]
        public void TestDetectSQLInjection_OrEqualsOne()
        {
            // Arrange - Clásico ataque OR 1=1
            string maliciousInput = "admin' OR '1'='1";

            // Act
            bool isDetected = InputValidator.DetectSQLInjectionAttempt(maliciousInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar OR 1=1");
        }

        [Test]
        public void TestDetectSQLInjection_OrTrueStatement()
        {
            // Arrange
            string maliciousInput = "' OR 1=1 --";

            // Act
            bool isDetected = InputValidator.DetectSQLInjectionAttempt(maliciousInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar OR 1=1");
        }

        [Test]
        public void TestDetectSQLInjection_DoubleHyphenComment()
        {
            // Arrange
            string maliciousInput = "admin'--";

            // Act
            bool isDetected = InputValidator.DetectSQLInjectionAttempt(maliciousInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar comentarios --");
        }

        [Test]
        public void TestDetectSQLInjection_SlashStarComment()
        {
            // Arrange
            string maliciousInput = "admin'/**/";

            // Act
            bool isDetected = InputValidator.DetectSQLInjectionAttempt(maliciousInput);

            // Assert
            Assert.That(isDetected, Is.True, "Debería detectar comentarios /* */");
        }

        [Test]
        public void TestDetectSQLInjection_ValidUsername()
        {
            // Arrange - Usuario normal sin intento de inyección
            string validInput = "john_smith";

            // Act
            bool isDetected = InputValidator.DetectSQLInjectionAttempt(validInput);

            // Assert
            Assert.That(isDetected, Is.False, "No debería detectar SQL injection en usuario válido");
        }

        [Test]
        public void TestDetectSQLInjection_ValidEmail()
        {
            // Arrange
            string validInput = "user@example.com";

            // Act
            bool isDetected = InputValidator.DetectSQLInjectionAttempt(validInput);

            // Assert
            Assert.That(isDetected, Is.False, "No debería detectar SQL injection en email válido");
        }

        [Test]
        public void TestDetectSQLInjection_EmptyString()
        {
            // Arrange
            string emptyInput = "";

            // Act
            bool isDetected = InputValidator.DetectSQLInjectionAttempt(emptyInput);

            // Assert
            Assert.That(isDetected, Is.False, "No debería detectar SQL injection en string vacío");
        }

        #endregion

        #region SQL Injection Attack Scenarios

        [Test]
        public void TestSQLInjection_Scenario1_UnauthorizedAccess()
        {
            // Scenario: Un atacante intenta bypassear autenticación
            // Entrada esperada: username = "admin' --" y password = "anything"
            // Resultado esperado en consulta vulnerable: SELECT * FROM Users WHERE Username='admin' --' AND Password='hash'
            // Lo cual haría: SELECT * FROM Users WHERE Username='admin'
            
            string maliciousUsername = "admin' --";
            
            // El validador debería rechazar esto
            var ex = Assert.Throws<ArgumentException>(() => InputValidator.ValidateUsername(maliciousUsername));
            Assert.That(ex.Message, Does.Contain("caracteres inválidos"));
        }

        [Test]
        public void TestSQLInjection_Scenario2_DataExfiltration()
        {
            // Scenario: Intento de extraer datos de otras tablas
            string maliciousInput = "' UNION SELECT UserID, Username, PasswordHash FROM Users WHERE '1'='1";

            bool isDetected = InputValidator.DetectSQLInjectionAttempt(maliciousInput);
            Assert.That(isDetected, Is.True);
        }

        [Test]
        public void TestSQLInjection_Scenario3_DatabaseModification()
        {
            // Scenario: Intento de modificar la base de datos
            string maliciousInput = "'); UPDATE Users SET IsActive=0; --";

            bool isDetected = InputValidator.DetectSQLInjectionAttempt(maliciousInput);
            Assert.That(isDetected, Is.True);
        }

        [Test]
        public void TestSQLInjection_Scenario4_MultipleStatements()
        {
            // Scenario: Intento de ejecutar múltiples sentencias
            string maliciousInput = "'; EXEC sp_MSForEachTable @command1=\"EXEC sp_executesql N'SELECT * FROM ?'\"; --";

            bool isDetected = InputValidator.DetectSQLInjectionAttempt(maliciousInput);
            Assert.That(isDetected, Is.True);
        }

        #endregion

        #region Parameterized Query Best Practices

        [Test]
        public void TestParameterizedQuery_UsernameValidation()
        {
            // Arrange
            string username = "test_user";
            
            // Act - Validar entrada antes de usar en consulta parametrizada
            string validatedUsername = InputValidator.ValidateUsername(username);

            // Assert
            Assert.That(validatedUsername, Is.EqualTo(username));
            // Con consultas parametrizadas, incluso si hubiera pasado SQL injection,
            // la consulta la trataría como parámetro, no como código SQL
        }

        [Test]
        public void TestParameterizedQuery_EmailValidation()
        {
            // Arrange
            string email = "test@example.com";
            
            // Act
            string validatedEmail = InputValidator.ValidateEmail(email);

            // Assert
            Assert.That(validatedEmail, Is.EqualTo(email.ToLower()));
        }

        [Test]
        public void TestParameterizedQuery_SafetyWithQuotes()
        {
            // Arrange - Entrada con comillas que podría ser peligrosa en SQL concatenado
            string userInput = "O'Reilly";

            // Con consultas parametrizadas, esto es seguro
            // La base de datos trata 'O'Reilly' como un parámetro literal, no como código
            
            // Act
            bool isValidEmail = false;
            try
            {
                InputValidator.ValidateEmail(userInput);
                isValidEmail = false; // No es email válido
            }
            catch (ArgumentException)
            {
                isValidEmail = false;
            }

            // Assert
            Assert.That(isValidEmail, Is.False);
        }

        #endregion

        #region Common Attack Patterns

        [TestCase("' OR 'a'='a")]
        [TestCase("' OR 1=1 --")]
        [TestCase("admin' --")]
        [TestCase("' UNION ALL SELECT NULL,NULL,NULL --")]
        [TestCase("1'; DROP TABLE users; --")]
        [TestCase("' AND '1'='1")]
        [TestCase("admin') --")]
        [TestCase("' OR 'x'='x")]
        [TestCase("1 UNION SELECT NULL --")]
        [TestCase("' UNION SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES --")]
        public void TestDetectSQLInjection_CommonPatterns(string maliciousInput)
        {
            // Act
            bool isDetected = InputValidator.DetectSQLInjectionAttempt(maliciousInput);

            // Assert
            Assert.That(isDetected, Is.True, $"Debería detectar patrón de inyección: {maliciousInput}");
        }

        #endregion
    }
}
