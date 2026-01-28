using System;

namespace SafeVault.Models
{
    /// <summary>
    /// Enumeración de roles disponibles en el sistema
    /// </summary>
    public enum UserRole
    {
        /// <summary>Usuario sin permisos específicos</summary>
        None = 0,

        /// <summary>Usuario estándar con acceso a funciones básicas</summary>
        User = 1,

        /// <summary>Moderador con acceso a funciones ampliadas</summary>
        Moderator = 2,

        /// <summary>Administrador con acceso total al sistema</summary>
        Admin = 4,

        /// <summary>Super administrador con control total</summary>
        SuperAdmin = 8
    }

    /// <summary>
    /// Clase para manejar permisos y autorización basada en roles
    /// </summary>
    public class RolePermission
    {
        /// <summary>Rol del usuario</summary>
        public UserRole Role { get; set; }

        /// <summary>Nombre legible del rol</summary>
        public string RoleName { get; set; }

        /// <summary>Descripción del rol</summary>
        public string Description { get; set; }

        /// <summary>Permisos asociados al rol</summary>
        public string[] Permissions { get; set; }

        /// <summary>Constructor de RolePermission</summary>
        public RolePermission(UserRole role, string roleName, string description, string[] permissions)
        {
            Role = role;
            RoleName = roleName;
            Description = description;
            Permissions = permissions ?? Array.Empty<string>();
        }

        /// <summary>
        /// Verifica si el rol tiene un permiso específico
        /// </summary>
        public bool HasPermission(string permission)
        {
            if (string.IsNullOrWhiteSpace(permission))
                return false;

            return Array.Exists(Permissions, p => p.Equals(permission, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Obtiene las definiciones de roles del sistema
        /// </summary>
        public static Dictionary<UserRole, RolePermission> GetRoleDefinitions()
        {
            return new Dictionary<UserRole, RolePermission>
            {
                {
                    UserRole.None,
                    new RolePermission(
                        UserRole.None,
                        "None",
                        "Usuario sin permisos",
                        Array.Empty<string>()
                    )
                },
                {
                    UserRole.User,
                    new RolePermission(
                        UserRole.User,
                        "User",
                        "Usuario estándar",
                        new[] { "view_profile", "edit_profile", "view_dashboard" }
                    )
                },
                {
                    UserRole.Moderator,
                    new RolePermission(
                        UserRole.Moderator,
                        "Moderator",
                        "Moderador del sistema",
                        new[] { "view_profile", "edit_profile", "view_dashboard", "view_users", "moderate_content", "view_logs" }
                    )
                },
                {
                    UserRole.Admin,
                    new RolePermission(
                        UserRole.Admin,
                        "Admin",
                        "Administrador",
                        new[] { "view_profile", "edit_profile", "view_dashboard", "view_users", "manage_users", "moderate_content", "view_logs", "view_admin_panel", "manage_roles" }
                    )
                },
                {
                    UserRole.SuperAdmin,
                    new RolePermission(
                        UserRole.SuperAdmin,
                        "SuperAdmin",
                        "Super administrador",
                        new[] { "view_profile", "edit_profile", "view_dashboard", "view_users", "manage_users", "moderate_content", "view_logs", "view_admin_panel", "manage_roles", "manage_system", "backup_database", "manage_security" }
                    )
                }
            };
        }
    }
}
