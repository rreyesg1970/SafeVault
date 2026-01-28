using System;
using System.Collections.Generic;

namespace SafeVault.Models
{
    /// <summary>
    /// Modelo de datos para un Usuario
    /// </summary>
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string PasswordSalt { get; set; }
        public UserRole Role { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public bool IsActive { get; set; }
        public int FailedLoginAttempts { get; set; }
        public DateTime? LastLogin { get; set; }

        public User()
        {
            CreatedDate = DateTime.Now;
            LastModifiedDate = DateTime.Now;
            IsActive = true;
            Role = UserRole.User;
            FailedLoginAttempts = 0;
        }

        public override string ToString()
        {
            return $"User[ID: {UserID}, Username: {Username}, Email: {Email}, Role: {Role}, Active: {IsActive}]";
        }

        /// <summary>
        /// Verifica si la cuenta está bloqueada por demasiados intentos fallidos
        /// </summary>
        public bool IsLockedOut(int maxAttempts = 5)
        {
            return FailedLoginAttempts >= maxAttempts;
        }

        /// <summary>
        /// Incrementa el contador de intentos fallidos
        /// </summary>
        public void IncrementFailedLoginAttempts()
        {
            FailedLoginAttempts++;
        }

        /// <summary>
        /// Resetea el contador de intentos fallidos
        /// </summary>
        public void ResetFailedLoginAttempts()
        {
            FailedLoginAttempts = 0;
        }

        /// <summary>
        /// Actualiza el registro del último login
        /// </summary>
        public void UpdateLastLogin()
        {
            LastLogin = DateTime.UtcNow;
            ResetFailedLoginAttempts();
        }

        /// <summary>
        /// Verifica si el usuario es administrador
        /// </summary>
        public bool IsAdmin()
        {
            return Role == UserRole.Admin || Role == UserRole.SuperAdmin;
        }

        /// <summary>
        /// Verifica si el usuario es moderador
        /// </summary>
        public bool IsModerator()
        {
            return Role == UserRole.Moderator || Role >= UserRole.Admin;
        }

        /// <summary>
        /// Verifica si el usuario es SuperAdmin
        /// </summary>
        public bool IsSuperAdmin()
        {
            return Role == UserRole.SuperAdmin;
        }
    }

    /// <summary>
    /// Modelo para registrar intentos de login
    /// </summary>
    public class LoginAttempt
    {
        public int AttemptID { get; set; }
        public int UserID { get; set; }
        public DateTime AttemptDate { get; set; }
        public bool IsSuccessful { get; set; }
        public string IPAddress { get; set; }
        public string UserAgent { get; set; }
    }

    /// <summary>
    /// Modelo para auditoría de cambios
    /// </summary>
    public class AuditLog
    {
        public int LogID { get; set; }
        public int UserID { get; set; }
        public string Action { get; set; }
        public string TableName { get; set; }
        public string ChangedData { get; set; }
        public DateTime ChangeDate { get; set; }
    }
}
