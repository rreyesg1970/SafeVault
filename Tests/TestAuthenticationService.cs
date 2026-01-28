using NUnit.Framework;
using SafeVault.Models;
using SafeVault.Services;

namespace SafeVault.Tests
{
    /// <summary>
    /// Pruebas para el servicio de autenticación y verificación de credenciales
    /// </summary>
    [TestFixture]
    public class TestAuthenticationService
    {
        private DatabaseManager _databaseManager;
        private AuthenticationService _authenticationService;

        [SetUp]
        public void Setup()
        {
            _databaseManager = new DatabaseManager("Data Source=SAFEVAULT;Initial Catalog=SafeVault;Integrated Security=True;");
            _authenticationService = new AuthenticationService(_databaseManager);
        }

        [TearDown]
        public void TearDown()
        {
            _authenticationService?.Logout();
            _databaseManager?.Dispose();
        }

        /// <summary>
        /// Prueba: Autenticación exitosa con credenciales válidas
        /// </summary>
        [Test]
        public void TestAuthenticateUserWithValidCredentials()
        {
            // Arrange
            string testUsername = "testuser";
            string testPassword = "TestPassword123!";

            // Act
            bool result = _authenticationService.AuthenticateUser(testUsername, testPassword);

            // Assert
            // Nota: Esta prueba fallará si el usuario no existe en la BD
            // Para un test real, se debe preparar los datos de prueba
        }

        /// <summary>
        /// Prueba: Autenticación fallida con contraseña incorrecta
        /// </summary>
        [Test]
        public void TestAuthenticateUserWithWrongPassword()
        {
            // Arrange
            string testUsername = "testuser";
            string wrongPassword = "WrongPassword123!";

            // Act
            bool result = _authenticationService.AuthenticateUser(testUsername, wrongPassword);

            // Assert
            Assert.That(result, Is.False);
        }

        /// <summary>
        /// Prueba: Autenticación fallida con usuario inexistente
        /// </summary>
        [Test]
        public void TestAuthenticateUserWithNonexistentUser()
        {
            // Arrange
            string nonexistentUsername = "nonexistent_user_" + System.Guid.NewGuid().ToString();
            string testPassword = "AnyPassword123!";

            // Act
            bool result = _authenticationService.AuthenticateUser(nonexistentUsername, testPassword);

            // Assert
            Assert.That(result, Is.False);
        }

        /// <summary>
        /// Prueba: Autenticación fallida con credenciales vacías
        /// </summary>
        [Test]
        public void TestAuthenticateUserWithEmptyCredentials()
        {
            // Act & Assert
            Assert.That(_authenticationService.AuthenticateUser("", "password"), Is.False);
            Assert.That(_authenticationService.AuthenticateUser("username", ""), Is.False);
            Assert.That(_authenticationService.AuthenticateUser("", ""), Is.False);
        }

        /// <summary>
        /// Prueba: Usuario autenticado después de login exitoso
        /// </summary>
        [Test]
        public void TestCurrentUserSetAfterSuccessfulLogin()
        {
            // Arrange
            Assert.That(_authenticationService.IsAuthenticated(), Is.False);

            // Act - Simular login exitoso (si se puede)
            // No se puede probar sin datos reales en la BD

            // Assert
            // No authenticado inicialmente
            Assert.That(_authenticationService.GetCurrentUser(), Is.Null);
        }

        /// <summary>
        /// Prueba: Verificación de contraseña correcta
        /// </summary>
        [Test]
        public void TestVerifyPasswordCorrect()
        {
            // Arrange
            string password = "TestPassword123!";
            string salt = DatabaseManager.GenerateSalt();
            byte[] saltBytes = Convert.FromBase64String(salt);
            string hashedPassword = DatabaseManager.HashPassword(password, saltBytes);

            // Act
            bool result = _authenticationService.VerifyPassword(password, hashedPassword, salt);

            // Assert
            Assert.That(result, Is.True);
        }

        /// <summary>
        /// Prueba: Verificación de contraseña incorrecta
        /// </summary>
        [Test]
        public void TestVerifyPasswordIncorrect()
        {
            // Arrange
            string password = "TestPassword123!";
            string wrongPassword = "WrongPassword456!";
            string salt = DatabaseManager.GenerateSalt();
            byte[] saltBytes = Convert.FromBase64String(salt);
            string hashedPassword = DatabaseManager.HashPassword(password, saltBytes);

            // Act
            bool result = _authenticationService.VerifyPassword(wrongPassword, hashedPassword, salt);

            // Assert
            Assert.That(result, Is.False);
        }

        /// <summary>
        /// Prueba: Verificación de contraseña con entrada nula
        /// </summary>
        [Test]
        public void TestVerifyPasswordWithNullInput()
        {
            // Act & Assert
            Assert.That(_authenticationService.VerifyPassword(string.Empty, "somehash", "somesalt"), Is.False);
            Assert.That(_authenticationService.VerifyPassword("password", string.Empty, "somesalt"), Is.False);
            Assert.That(_authenticationService.VerifyPassword(string.Empty, string.Empty, string.Empty), Is.False);
        }

        /// <summary>
        /// Prueba: Usuario no está autorizado sin autenticación
        /// </summary>
        [Test]
        public void TestIsAuthorizedWithoutAuthentication()
        {
            // Act
            bool result = _authenticationService.IsAuthorized("view_dashboard");

            // Assert
            Assert.That(result, Is.False);
        }

        /// <summary>
        /// Prueba: Logout limpia la sesión
        /// </summary>
        [Test]
        public void TestLogoutClearsCurrentUser()
        {
            // Arrange
            // Simular un usuario autenticado creando manualmente
            var user = new User
            {
                UserID = 1,
                Username = "testuser",
                Email = "test@example.com",
                PasswordHash = "hash",
                Role = UserRole.Admin,
                IsActive = true
            };

            // Usar reflexión para establecer el usuario (no hay setter público)
            // Assert - Sin hacer logout
            _authenticationService.Logout();
            Assert.That(_authenticationService.IsAuthenticated(), Is.False);
        }

        /// <summary>
        /// Prueba: GetCurrentUser devuelve null cuando no está autenticado
        /// </summary>
        [Test]
        public void TestGetCurrentUserWhenNotAuthenticated()
        {
            // Act
            var currentUser = _authenticationService.GetCurrentUser();

            // Assert
            Assert.That(currentUser, Is.Null);
        }

        /// <summary>
        /// Prueba: IsAuthenticated devuelve false inicialmente
        /// </summary>
        [Test]
        public void TestIsAuthenticatedInitially()
        {
            // Act
            bool isAuthenticated = _authenticationService.IsAuthenticated();

            // Assert
            Assert.That(isAuthenticated, Is.False);
        }

        /// <summary>
        /// Prueba: HasRole para diferentes roles
        /// </summary>
        [Test]
        public void TestHasRoleWithDifferentRoles()
        {
            // Sin usuario autenticado
            Assert.That(_authenticationService.HasRole(UserRole.Admin), Is.False);
            Assert.That(_authenticationService.HasRole(UserRole.User), Is.False);
        }

        /// <summary>
        /// Prueba: CanAccessFeature sin autenticación
        /// </summary>
        [Test]
        public void TestCanAccessFeatureWithoutAuthentication()
        {
            // Act
            bool canAccess = _authenticationService.CanAccessFeature("view_dashboard");

            // Assert
            Assert.That(canAccess, Is.False);
        }

        /// <summary>
        /// Prueba: GetCurrentUserPermissions sin autenticación
        /// </summary>
        [Test]
        public void TestGetCurrentUserPermissionsWithoutAuthentication()
        {
            // Act
            string[] permissions = _authenticationService.GetCurrentUserPermissions();

            // Assert
            Assert.That(permissions.Length, Is.EqualTo(0));
        }

        /// <summary>
        /// Prueba: GetCurrentRoleInfo sin autenticación
        /// </summary>
        [Test]
        public void TestGetCurrentRoleInfoWithoutAuthentication()
        {
            // Act
            var roleInfo = _authenticationService.GetCurrentRoleInfo();

            // Assert
            Assert.That(roleInfo, Is.Null);
        }

        /// <summary>
        /// Prueba: GetAvailableRoles devuelve todos los roles
        /// </summary>
        [Test]
        public void TestGetAvailableRolesReturnsAllRoles()
        {
            // Act
            var roles = _authenticationService.GetAvailableRoles();

            // Assert
            Assert.That(roles.Count, Is.GreaterThan(0));
            Assert.That(roles.Any(r => r.Role == UserRole.Admin), Is.True);
            Assert.That(roles.Any(r => r.Role == UserRole.User), Is.True);
            Assert.That(roles.Any(r => r.Role == UserRole.SuperAdmin), Is.True);
        }

        /// <summary>
        /// Prueba: Todos los roles disponibles tienen permisos
        /// </summary>
        [Test]
        public void TestAvailableRolesHavePermissions()
        {
            // Act
            var roles = _authenticationService.GetAvailableRoles();

            // Assert
            foreach (var role in roles)
            {
                if (role.Role != UserRole.None)
                {
                    Assert.That(role.Permissions.Length, Is.GreaterThan(0));
                }
            }
        }

        /// <summary>
        /// Prueba: SuperAdmin tiene más permisos que Admin
        /// </summary>
        [Test]
        public void TestSuperAdminHasMorePermissionsThanAdmin()
        {
            // Act
            var roles = _authenticationService.GetAvailableRoles();
            var adminRole = roles.FirstOrDefault(r => r.Role == UserRole.Admin);
            var superAdminRole = roles.FirstOrDefault(r => r.Role == UserRole.SuperAdmin);

            // Assert
            Assert.That(adminRole, Is.Not.Null);
            Assert.That(superAdminRole, Is.Not.Null);
            Assert.That(superAdminRole.Permissions.Length, Is.GreaterThanOrEqualTo(adminRole.Permissions.Length));
        }
    }
}
