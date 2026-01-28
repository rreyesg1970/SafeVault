using NUnit.Framework;
using SafeVault.Models;
using SafeVault.Services;

namespace SafeVault.Tests
{
    /// <summary>
    /// Pruebas para el servicio de autorización y control de acceso basado en roles (RBAC)
    /// </summary>
    [TestFixture]
    public class TestAuthorizationService
    {
        private DatabaseManager _databaseManager;
        private AuthenticationService _authenticationService;
        private AuthorizationService _authorizationService;

        [SetUp]
        public void Setup()
        {
            _databaseManager = new DatabaseManager("Data Source=SAFEVAULT;Initial Catalog=SafeVault;Integrated Security=True;");
            _authenticationService = new AuthenticationService(_databaseManager);
            _authorizationService = new AuthorizationService(_authenticationService);
        }

        [TearDown]
        public void TearDown()
        {
            _authenticationService?.Logout();
            _databaseManager?.Dispose();
        }

        /// <summary>
        /// Prueba: Usuario no autenticado no puede acceder a características
        /// </summary>
        [Test]
        public void TestUnauthenticatedUserCannotAccessFeatures()
        {
            // Act
            bool canAccess = _authorizationService.CanAccessFeature("view_dashboard");

            // Assert
            Assert.That(canAccess, Is.False);
        }

        /// <summary>
        /// Prueba: Verificación de acceso al panel de administración
        /// </summary>
        [Test]
        public void TestCanAccessAdminPanel()
        {
            // Sin autenticación
            Assert.That(_authorizationService.CanAccessAdminPanel(), Is.False);
        }

        /// <summary>
        /// Prueba: Verificación de permisos para gestionar usuarios
        /// </summary>
        [Test]
        public void TestCanManageUsers()
        {
            // Sin autenticación
            Assert.That(_authorizationService.CanManageUsers(), Is.False);
        }

        /// <summary>
        /// Prueba: Verificación de permisos para ver logs
        /// </summary>
        [Test]
        public void TestCanViewLogs()
        {
            // Sin autenticación
            Assert.That(_authorizationService.CanViewLogs(), Is.False);
        }

        /// <summary>
        /// Prueba: Verificación de permisos para moderar contenido
        /// </summary>
        [Test]
        public void TestCanModerateContent()
        {
            // Sin autenticación
            Assert.That(_authorizationService.CanModerateContent(), Is.False);
        }

        /// <summary>
        /// Prueba: Verificación de permisos para hacer backup
        /// </summary>
        [Test]
        public void TestCanBackupDatabase()
        {
            // Sin autenticación
            Assert.That(_authorizationService.CanBackupDatabase(), Is.False);
        }

        /// <summary>
        /// Prueba: Verificación de permisos para gestionar roles
        /// </summary>
        [Test]
        public void TestCanManageRoles()
        {
            // Sin autenticación
            Assert.That(_authorizationService.CanManageRoles(), Is.False);
        }

        /// <summary>
        /// Prueba: Verificación de permisos para gestionar sistema
        /// </summary>
        [Test]
        public void TestCanManageSystem()
        {
            // Sin autenticación
            Assert.That(_authorizationService.CanManageSystem(), Is.False);
        }

        /// <summary>
        /// Prueba: GetAccessibleFeatures sin autenticación retorna vacío
        /// </summary>
        [Test]
        public void TestGetAccessibleFeaturesWithoutAuthentication()
        {
            // Act
            var features = _authorizationService.GetAccessibleFeatures();

            // Assert
            Assert.That(features.Count, Is.EqualTo(0));
        }

        /// <summary>
        /// Prueba: GetPermissionsSummary sin autenticación
        /// </summary>
        [Test]
        public void TestGetPermissionsSummaryWithoutAuthentication()
        {
            // Act
            string summary = _authorizationService.GetPermissionsSummary();

            // Assert
            Assert.That(summary, Does.Contain("No autenticado"));
        }

        /// <summary>
        /// Prueba: RoleHasPermission para Admin
        /// </summary>
        [Test]
        public void TestRoleHasPermissionForAdmin()
        {
            // Act & Assert
            Assert.That(_authorizationService.RoleHasPermission(UserRole.Admin, "manage_users"), Is.True);
            Assert.That(_authorizationService.RoleHasPermission(UserRole.Admin, "view_admin_panel"), Is.True);
        }

        /// <summary>
        /// Prueba: RoleHasPermission para User regular
        /// </summary>
        [Test]
        public void TestRoleHasPermissionForRegularUser()
        {
            // Act & Assert
            Assert.That(_authorizationService.RoleHasPermission(UserRole.User, "view_dashboard"), Is.True);
            Assert.That(_authorizationService.RoleHasPermission(UserRole.User, "manage_users"), Is.False);
        }

        /// <summary>
        /// Prueba: RoleHasPermission para Moderator
        /// </summary>
        [Test]
        public void TestRoleHasPermissionForModerator()
        {
            // Act & Assert
            Assert.That(_authorizationService.RoleHasPermission(UserRole.Moderator, "moderate_content"), Is.True);
            Assert.That(_authorizationService.RoleHasPermission(UserRole.Moderator, "view_logs"), Is.True);
            Assert.That(_authorizationService.RoleHasPermission(UserRole.Moderator, "manage_system"), Is.False);
        }

        /// <summary>
        /// Prueba: RoleHasPermission para SuperAdmin
        /// </summary>
        [Test]
        public void TestRoleHasPermissionForSuperAdmin()
        {
            // Act & Assert
            Assert.That(_authorizationService.RoleHasPermission(UserRole.SuperAdmin, "manage_system"), Is.True);
            Assert.That(_authorizationService.RoleHasPermission(UserRole.SuperAdmin, "backup_database"), Is.True);
            Assert.That(_authorizationService.RoleHasPermission(UserRole.SuperAdmin, "view_dashboard"), Is.True);
        }

        /// <summary>
        /// Prueba: GetRolePermissions devuelve los permisos correctos
        /// </summary>
        [Test]
        public void TestGetRolePermissionsReturnsCorrectPermissions()
        {
            // Act
            var userPermissions = _authorizationService.GetRolePermissions(UserRole.User);
            var adminPermissions = _authorizationService.GetRolePermissions(UserRole.Admin);

            // Assert
            Assert.That(userPermissions.Length, Is.GreaterThan(0));
            Assert.That(adminPermissions.Length, Is.GreaterThan(userPermissions.Length));
        }

        /// <summary>
        /// Prueba: GetRolePermissions para role no definido
        /// </summary>
        [Test]
        public void TestGetRolePermissionsForUndefinedRole()
        {
            // Act
            var nonePermissions = _authorizationService.GetRolePermissions(UserRole.None);

            // Assert
            Assert.That(nonePermissions.Length, Is.EqualTo(0));
        }

        /// <summary>
        /// Prueba: GetFeatureAccessMatrix retorna la matriz de acceso
        /// </summary>
        [Test]
        public void TestGetFeatureAccessMatrixReturnsMatrix()
        {
            // Act
            var matrix = _authorizationService.GetFeatureAccessMatrix();

            // Assert
            Assert.That(matrix.Count, Is.GreaterThan(0));
            Assert.That(matrix.ContainsKey("view_dashboard"), Is.True);
            Assert.That(matrix.ContainsKey("manage_users"), Is.True);
        }

        /// <summary>
        /// Prueba: Matriz de acceso muestra que Admin puede acceder a admin_panel
        /// </summary>
        [Test]
        public void TestFeatureAccessMatrixShowsAdminAccess()
        {
            // Act
            var matrix = _authorizationService.GetFeatureAccessMatrix();

            // Assert
            Assert.That(matrix["view_admin_panel"].Contains(UserRole.Admin), Is.True);
            Assert.That(matrix["view_admin_panel"].Contains(UserRole.SuperAdmin), Is.True);
        }

        /// <summary>
        /// Prueba: Matriz de acceso muestra que User no puede acceder a admin_panel
        /// </summary>
        [Test]
        public void TestFeatureAccessMatrixShowsUserRestriction()
        {
            // Act
            var matrix = _authorizationService.GetFeatureAccessMatrix();

            // Assert
            Assert.That(matrix["view_admin_panel"].Contains(UserRole.User), Is.False);
            Assert.That(matrix["manage_users"].Contains(UserRole.User), Is.False);
        }

        /// <summary>
        /// Prueba: HasMinimumRole sin autenticación
        /// </summary>
        [Test]
        public void TestHasMinimumRoleWithoutAuthentication()
        {
            // Act
            bool result = _authorizationService.HasMinimumRole(UserRole.Admin);

            // Assert
            Assert.That(result, Is.False);
        }

        /// <summary>
        /// Prueba: Jerarquía de roles (SuperAdmin > Admin > Moderator > User > None)
        /// </summary>
        [Test]
        public void TestRoleHierarchy()
        {
            // Act & Assert
            Assert.That(UserRole.SuperAdmin, Is.GreaterThan(UserRole.Admin));
            Assert.That(UserRole.Admin, Is.GreaterThan(UserRole.Moderator));
            Assert.That(UserRole.Moderator, Is.GreaterThan(UserRole.User));
            Assert.That(UserRole.User, Is.GreaterThan(UserRole.None));
        }

        /// <summary>
        /// Prueba: Todas las características están definidas
        /// </summary>
        [Test]
        public void TestAllFeaturesAreDefined()
        {
            // Act
            var matrix = _authorizationService.GetFeatureAccessMatrix();

            // Assert
            var expectedFeatures = new[] {
                "view_dashboard", "view_profile", "edit_profile",
                "view_users", "manage_users", "moderate_content",
                "view_logs", "view_admin_panel", "manage_roles",
                "manage_system", "backup_database", "manage_security"
            };

            foreach (var feature in expectedFeatures)
            {
                Assert.That(matrix.ContainsKey(feature), Is.True, $"Característica '{feature}' no está definida");
            }
        }

        /// <summary>
        /// Prueba: User rol tiene los permisos básicos
        /// </summary>
        [Test]
        public void TestUserRoleHasBasicPermissions()
        {
            // Act
            var userPermissions = _authorizationService.GetRolePermissions(UserRole.User);

            // Assert
            Assert.That(userPermissions.Any(p => p == "view_dashboard"), Is.True);
            Assert.That(userPermissions.Any(p => p == "view_profile"), Is.True);
            Assert.That(userPermissions.Any(p => p == "edit_profile"), Is.True);
        }

        /// <summary>
        /// Prueba: Moderator rol incluye todos los permisos de User
        /// </summary>
        [Test]
        public void TestModeratorIncludesUserPermissions()
        {
            // Act
            var userPermissions = _authorizationService.GetRolePermissions(UserRole.User);
            var moderatorPermissions = _authorizationService.GetRolePermissions(UserRole.Moderator);

            // Assert
            foreach (var permission in userPermissions)
            {
                Assert.That(moderatorPermissions.Contains(permission), Is.True,
                    $"Moderator debe tener el permiso de User: {permission}");
            }
        }

        /// <summary>
        /// Prueba: Admin rol incluye todos los permisos de Moderator
        /// </summary>
        [Test]
        public void TestAdminIncludesModeratorPermissions()
        {
            // Act
            var moderatorPermissions = _authorizationService.GetRolePermissions(UserRole.Moderator);
            var adminPermissions = _authorizationService.GetRolePermissions(UserRole.Admin);

            // Assert
            foreach (var permission in moderatorPermissions)
            {
                Assert.That(adminPermissions.Contains(permission), Is.True,
                    $"Admin debe tener el permiso de Moderator: {permission}");
            }
        }

        /// <summary>
        /// Prueba: Acceso a característica con permisos múltiples
        /// </summary>
        [Test]
        public void TestAccessToFeatureWithMultiplePermissions()
        {
            // Act
            var matrix = _authorizationService.GetFeatureAccessMatrix();

            // Assert
            // view_admin_panel requiere manage_users y view_admin_panel
            // Solo Admin y SuperAdmin deberían tener acceso
            Assert.That(matrix["view_admin_panel"].Contains(UserRole.Admin), Is.True);
            Assert.That(matrix["view_admin_panel"].Contains(UserRole.SuperAdmin), Is.True);
            Assert.That(matrix["view_admin_panel"].Contains(UserRole.Moderator), Is.False);
            Assert.That(matrix["view_admin_panel"].Contains(UserRole.User), Is.False);
        }
    }
}
