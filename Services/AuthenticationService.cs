using System;
using System.Collections.Generic;
using System.Linq;
using SafeVault.Models;

namespace SafeVault.Services
{
    /// <summary>
    /// Servicio para manejar autenticación y autorización en SafeVault
    /// Proporciona funcionalidad de login, verificación de contraseñas y control de acceso basado en roles
    /// </summary>
    public class AuthenticationService
    {
        private readonly DatabaseManager _databaseManager;
        private readonly Dictionary<UserRole, RolePermission> _roleDefinitions;

        /// <summary>
        /// Usuario actualmente autenticado en la sesión
        /// </summary>
        public User? CurrentUser { get; private set; }

        /// <summary>
        /// Constructor del servicio de autenticación
        /// </summary>
        public AuthenticationService(DatabaseManager databaseManager)
        {
            _databaseManager = databaseManager ?? throw new ArgumentNullException(nameof(databaseManager));
            _roleDefinitions = RolePermission.GetRoleDefinitions();
        }

        /// <summary>
        /// Autentica un usuario verificando sus credenciales
        /// </summary>
        /// <param name="username">Nombre de usuario a autenticar</param>
        /// <param name="password">Contraseña del usuario</param>
        /// <returns>true si la autenticación es exitosa, false en caso contrario</returns>
        public bool AuthenticateUser(string username, string password)
        {
            try
            {
                // Validar entrada
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    LogAuthenticationAttempt(username, false, "Credenciales vacías");
                    return false;
                }

                // Obtener usuario de la base de datos
                var user = _databaseManager.GetUserObjectByUsername(username);

                if (user == null)
                {
                    LogAuthenticationAttempt(username, false, "Usuario no encontrado");
                    return false;
                }

                // Verificar contraseña (comparar hashes)
                if (!VerifyPassword(password, user.PasswordHash, user.PasswordSalt))
                {
                    LogAuthenticationAttempt(username, false, "Contraseña incorrecta");
                    return false;
                }

                // Establecer usuario actual
                CurrentUser = user;
                user.UpdateLastLogin();
                LogAuthenticationAttempt(username, true, "Autenticación exitosa");

                return true;
            }
            catch (Exception ex)
            {
                LogAuthenticationAttempt(username, false, $"Error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Verifica si una contraseña en texto plano coincide con su hash almacenado
        /// </summary>
        /// <param name="inputPassword">Contraseña ingresada por el usuario</param>
        /// <param name="storedHash">Hash almacenado en la base de datos</param>
        /// <param name="salt">Salt almacenado en la base de datos</param>
        /// <returns>true si las contraseñas coinciden, false en caso contrario</returns>
        public bool VerifyPassword(string inputPassword, string storedHash, string salt)
        {
            if (string.IsNullOrWhiteSpace(inputPassword) || string.IsNullOrWhiteSpace(storedHash) || string.IsNullOrWhiteSpace(salt))
                return false;

            try
            {
                // Convertir el salt base64 a bytes
                byte[] saltBytes = Convert.FromBase64String(salt);
                
                // Generar hash de la contraseña ingresada con el salt original
                var inputHash = DatabaseManager.HashPassword(inputPassword, saltBytes);
                
                // Comparar de forma segura
                return CompareHashes(inputHash, storedHash);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Compara dos hashes de contraseña de forma segura
        /// </summary>
        private bool CompareHashes(string hash1, string hash2)
        {
            if (string.IsNullOrEmpty(hash1) || string.IsNullOrEmpty(hash2))
                return false;

            if (hash1.Length != hash2.Length)
                return false;

            int differences = 0;
            for (int i = 0; i < hash1.Length; i++)
            {
                if (hash1[i] != hash2[i])
                    differences++;
            }

            return differences == 0;
        }

        /// <summary>
        /// Verifica si el usuario actual tiene autorización para una acción
        /// </summary>
        /// <param name="requiredPermission">Permiso requerido</param>
        /// <returns>true si está autorizado, false en caso contrario</returns>
        public bool IsAuthorized(string requiredPermission)
        {
            if (CurrentUser == null)
                return false;

            if (string.IsNullOrWhiteSpace(requiredPermission))
                return false;

            // Obtener los permisos del rol del usuario
            if (!_roleDefinitions.TryGetValue(CurrentUser.Role, out var rolePermission))
                return false;

            return rolePermission.HasPermission(requiredPermission);
        }

        /// <summary>
        /// Verifica si el usuario actual tiene un rol específico
        /// </summary>
        /// <param name="requiredRole">Rol requerido</param>
        /// <returns>true si el usuario tiene el rol, false en caso contrario</returns>
        public bool HasRole(UserRole requiredRole)
        {
            if (CurrentUser == null)
                return false;

            // Un administrador superior tiene acceso a todos los roles
            if (CurrentUser.Role == UserRole.SuperAdmin)
                return true;

            return CurrentUser.Role == requiredRole || CurrentUser.Role > requiredRole;
        }

        /// <summary>
        /// Verifica si el usuario actual tiene acceso a una característica específica
        /// </summary>
        /// <param name="featureName">Nombre de la característica</param>
        /// <returns>true si tiene acceso, false en caso contrario</returns>
        public bool CanAccessFeature(string featureName)
        {
            return IsAuthorized(featureName);
        }

        /// <summary>
        /// Obtiene todos los permisos del usuario actual
        /// </summary>
        /// <returns>Array de permisos disponibles</returns>
        public string[] GetCurrentUserPermissions()
        {
            if (CurrentUser == null)
                return Array.Empty<string>();

            if (!_roleDefinitions.TryGetValue(CurrentUser.Role, out var rolePermission))
                return Array.Empty<string>();

            return rolePermission.Permissions;
        }

        /// <summary>
        /// Obtiene información del rol actual
        /// </summary>
        /// <returns>Información del RolePermission o null</returns>
        public RolePermission? GetCurrentRoleInfo()
        {
            if (CurrentUser == null)
                return null;

            _roleDefinitions.TryGetValue(CurrentUser.Role, out var rolePermission);
            return rolePermission;
        }

        /// <summary>
        /// Cierra la sesión del usuario actual
        /// </summary>
        public void Logout()
        {
            if (CurrentUser != null)
            {
                LogAuthenticationAttempt(CurrentUser.Username, true, "Cierre de sesión");
                CurrentUser = null;
            }
        }

        /// <summary>
        /// Registra un intento de autenticación en el sistema
        /// </summary>
        private void LogAuthenticationAttempt(string username, bool success, string message)
        {
            var timestamp = DateTime.UtcNow;
            var logMessage = $"[{timestamp:yyyy-MM-dd HH:mm:ss}] {(success ? "✓" : "✗")} {username}: {message}";
            Console.WriteLine(logMessage);
        }

        /// <summary>
        /// Obtiene una lista de todos los roles disponibles
        /// </summary>
        /// <returns>Lista de RolePermission</returns>
        public List<RolePermission> GetAvailableRoles()
        {
            return _roleDefinitions.Values.ToList();
        }

        /// <summary>
        /// Verifica si el usuario actual está autenticado
        /// </summary>
        /// <returns>true si hay un usuario autenticado, false en caso contrario</returns>
        public bool IsAuthenticated()
        {
            return CurrentUser != null;
        }

        /// <summary>
        /// Obtiene la información del usuario actual
        /// </summary>
        /// <returns>El usuario actual o null si no está autenticado</returns>
        public User? GetCurrentUser()
        {
            return CurrentUser;
        }
    }
}
