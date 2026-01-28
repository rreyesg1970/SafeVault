using System;
using System.Collections.Generic;
using SafeVault.Models;

namespace SafeVault.Services
{
    /// <summary>
    /// Servicio de autorización para gestionar el control de acceso basado en roles (RBAC)
    /// Verifica permisos y asegurar que los usuarios solo accedan a recursos permitidos
    /// </summary>
    public class AuthorizationService
    {
        private readonly Dictionary<UserRole, RolePermission> _roleDefinitions;
        private readonly AuthenticationService _authenticationService;

        // Definición de características del sistema y sus permisos requeridos
        private readonly Dictionary<string, string[]> _featurePermissions = new()
        {
            { "view_dashboard", new[] { "view_dashboard" } },
            { "view_profile", new[] { "view_profile" } },
            { "edit_profile", new[] { "edit_profile" } },
            { "view_users", new[] { "view_users" } },
            { "manage_users", new[] { "manage_users" } },
            { "moderate_content", new[] { "moderate_content" } },
            { "view_logs", new[] { "view_logs" } },
            { "view_admin_panel", new[] { "manage_users", "view_admin_panel" } },
            { "manage_roles", new[] { "manage_roles" } },
            { "manage_system", new[] { "manage_system" } },
            { "backup_database", new[] { "backup_database" } },
            { "manage_security", new[] { "manage_security" } }
        };

        /// <summary>
        /// Constructor del servicio de autorización
        /// </summary>
        public AuthorizationService(AuthenticationService authenticationService)
        {
            _authenticationService = authenticationService ?? throw new ArgumentNullException(nameof(authenticationService));
            _roleDefinitions = RolePermission.GetRoleDefinitions();
        }

        /// <summary>
        /// Verifica si el usuario actual tiene acceso a una característica específica
        /// </summary>
        /// <param name="featureName">Nombre de la característica a verificar</param>
        /// <returns>true si tiene acceso, false en caso contrario</returns>
        public bool CanAccessFeature(string featureName)
        {
            if (!_authenticationService.IsAuthenticated())
            {
                LogAuthorizationAttempt(null, featureName, false, "Usuario no autenticado");
                return false;
            }

            var currentUser = _authenticationService.GetCurrentUser();
            if (currentUser == null)
                return false;

            // Obtener permisos requeridos para la característica
            if (!_featurePermissions.TryGetValue(featureName.ToLower(), out var requiredPermissions))
            {
                // Si la característica no está definida, permitir acceso a SuperAdmin
                if (currentUser.Role == UserRole.SuperAdmin)
                {
                    LogAuthorizationAttempt(currentUser.Username, featureName, true, "SuperAdmin - Acceso a característica desconocida");
                    return true;
                }

                LogAuthorizationAttempt(currentUser.Username, featureName, false, "Característica no definida");
                return false;
            }

            // Verificar si el usuario tiene todos los permisos requeridos
            foreach (var permission in requiredPermissions)
            {
                if (!_authenticationService.IsAuthorized(permission))
                {
                    LogAuthorizationAttempt(currentUser.Username, featureName, false, $"Permiso requerido faltante: {permission}");
                    return false;
                }
            }

            LogAuthorizationAttempt(currentUser.Username, featureName, true, "Autorización exitosa");
            return true;
        }

        /// <summary>
        /// Verifica si el usuario actual puede ver el panel de administración
        /// </summary>
        /// <returns>true si tiene acceso, false en caso contrario</returns>
        public bool CanAccessAdminPanel()
        {
            return CanAccessFeature("view_admin_panel");
        }

        /// <summary>
        /// Verifica si el usuario actual puede gestionar usuarios
        /// </summary>
        /// <returns>true si tiene acceso, false en caso contrario</returns>
        public bool CanManageUsers()
        {
            return CanAccessFeature("manage_users");
        }

        /// <summary>
        /// Verifica si el usuario actual puede ver registros/logs
        /// </summary>
        /// <returns>true si tiene acceso, false en caso contrario</returns>
        public bool CanViewLogs()
        {
            return CanAccessFeature("view_logs");
        }

        /// <summary>
        /// Verifica si el usuario actual puede moderar contenido
        /// </summary>
        /// <returns>true si tiene acceso, false en caso contrario</returns>
        public bool CanModerateContent()
        {
            return CanAccessFeature("moderate_content");
        }

        /// <summary>
        /// Verifica si el usuario actual puede hacer backup de la base de datos
        /// </summary>
        /// <returns>true si tiene acceso, false en caso contrario</returns>
        public bool CanBackupDatabase()
        {
            return CanAccessFeature("backup_database");
        }

        /// <summary>
        /// Verifica si el usuario actual puede gestionar roles y permisos
        /// </summary>
        /// <returns>true si tiene acceso, false en caso contrario</returns>
        public bool CanManageRoles()
        {
            return CanAccessFeature("manage_roles");
        }

        /// <summary>
        /// Verifica si el usuario actual puede gestionar configuración del sistema
        /// </summary>
        /// <returns>true si tiene acceso, false en caso contrario</returns>
        public bool CanManageSystem()
        {
            return CanAccessFeature("manage_system");
        }

        /// <summary>
        /// Obtiene todas las características disponibles y si el usuario puede acceder a ellas
        /// </summary>
        /// <returns>Dictionary con nombre de característica y acceso disponible</returns>
        public Dictionary<string, bool> GetAccessibleFeatures()
        {
            var accessibleFeatures = new Dictionary<string, bool>();

            if (!_authenticationService.IsAuthenticated())
                return accessibleFeatures;

            foreach (var featureName in _featurePermissions.Keys)
            {
                accessibleFeatures[featureName] = CanAccessFeature(featureName);
            }

            return accessibleFeatures;
        }

        /// <summary>
        /// Obtiene una descripción detallada de los permisos del rol actual
        /// </summary>
        /// <returns>String con información de permisos</returns>
        public string GetPermissionsSummary()
        {
            var currentUser = _authenticationService.GetCurrentUser();
            if (currentUser == null)
                return "No autenticado";

            var roleInfo = _authenticationService.GetCurrentRoleInfo();
            if (roleInfo == null)
                return "Rol no definido";

            var permissions = _authenticationService.GetCurrentUserPermissions();
            return $"{roleInfo.RoleName}: {string.Join(", ", permissions)}";
        }

        /// <summary>
        /// Registra un intento de autorización en el sistema
        /// </summary>
        private void LogAuthorizationAttempt(string? username, string feature, bool success, string message)
        {
            var timestamp = DateTime.UtcNow;
            var user = username ?? "Anónimo";
            var logMessage = $"[{timestamp:yyyy-MM-dd HH:mm:ss}] {(success ? "✓" : "✗")} {user} → {feature}: {message}";
            Console.WriteLine(logMessage);
        }

        /// <summary>
        /// Verifica si un rol tiene un permiso específico
        /// </summary>
        /// <param name="role">Rol a verificar</param>
        /// <param name="permission">Permiso requerido</param>
        /// <returns>true si el rol tiene el permiso, false en caso contrario</returns>
        public bool RoleHasPermission(UserRole role, string permission)
        {
            if (!_roleDefinitions.TryGetValue(role, out var rolePermission))
                return false;

            return rolePermission.HasPermission(permission);
        }

        /// <summary>
        /// Obtiene todos los permisos de un rol específico
        /// </summary>
        /// <param name="role">Rol a consultar</param>
        /// <returns>Array de permisos del rol</returns>
        public string[] GetRolePermissions(UserRole role)
        {
            if (!_roleDefinitions.TryGetValue(role, out var rolePermission))
                return Array.Empty<string>();

            return rolePermission.Permissions;
        }

        /// <summary>
        /// Obtiene la matriz de características y qué roles pueden acceder a ellas
        /// </summary>
        /// <returns>Dictionary con característica y roles permitidos</returns>
        public Dictionary<string, List<UserRole>> GetFeatureAccessMatrix()
        {
            var matrix = new Dictionary<string, List<UserRole>>();

            foreach (var feature in _featurePermissions.Keys)
            {
                var allowedRoles = new List<UserRole>();

                foreach (var role in _roleDefinitions.Keys)
                {
                    if (role == UserRole.None) continue;

                    var roleInfo = _roleDefinitions[role];
                    bool hasAccess = true;

                    // Verificar que el rol tiene todos los permisos requeridos
                    foreach (var permission in _featurePermissions[feature])
                    {
                        if (!roleInfo.HasPermission(permission))
                        {
                            hasAccess = false;
                            break;
                        }
                    }

                    if (hasAccess)
                        allowedRoles.Add(role);
                }

                matrix[feature] = allowedRoles;
            }

            return matrix;
        }

        /// <summary>
        /// Verifica si el usuario actual tiene un rol mínimo requerido
        /// </summary>
        /// <param name="minimumRole">Rol mínimo requerido</param>
        /// <returns>true si el usuario tiene ese rol o superior, false en caso contrario</returns>
        public bool HasMinimumRole(UserRole minimumRole)
        {
            var currentUser = _authenticationService.GetCurrentUser();
            if (currentUser == null)
                return false;

            return currentUser.Role >= minimumRole;
        }
    }
}
