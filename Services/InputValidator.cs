using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace SafeVault.Services
{
    /// <summary>
    /// InputValidator proporciona métodos seguros para validar y sanitizar entrada de usuario
    /// Previene ataques XSS (Cross-Site Scripting) e inyecciones maliciosas
    /// </summary>
    public class InputValidator
    {
        // Caracteres especiales que se consideran peligrosos en SQL y JavaScript
        private static readonly HashSet<string> DangerousStrings = new HashSet<string>
        {
            "'", "\"", ";", "--", "/*", "*/", "\x00", "\x1a"
        };

        /// <summary>
        /// Valida y sanitiza un nombre de usuario
        /// </summary>
        /// <param name="username">Nombre de usuario a validar</param>
        /// <returns>Nombre de usuario sanitizado si es válido, de lo contrario null</returns>
        public static string ValidateUsername(string username)
        {
            // Verificar que no esté vacío
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("El nombre de usuario no puede estar vacío");
            }

            // Trimear espacios
            username = username.Trim();

            // Validar longitud
            if (username.Length < 3 || username.Length > 50)
            {
                throw new ArgumentException("El nombre de usuario debe tener entre 3 y 50 caracteres");
            }

            // Solo permitir caracteres alfanuméricos, guiones y guiones bajos
            if (!Regex.IsMatch(username, @"^[a-zA-Z0-9_-]+$"))
            {
                throw new ArgumentException("El nombre de usuario contiene caracteres inválidos. Solo se permiten letras, números, guiones y guiones bajos");
            }

            return username;
        }

        /// <summary>
        /// Valida y sanitiza una dirección de correo electrónico
        /// </summary>
        /// <param name="email">Email a validar</param>
        /// <returns>Email sanitizado si es válido, de lo contrario null</returns>
        public static string ValidateEmail(string email)
        {
            // Verificar que no esté vacío
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("El email no puede estar vacío");
            }

            // Trimear espacios
            email = email.Trim().ToLower();

            // Validar longitud
            if (email.Length > 100)
            {
                throw new ArgumentException("El email no puede exceder 100 caracteres");
            }

            // Validar formato de email usando expresión regular RFC 5322 simplificada
            string emailPattern = @"^[^\s@]+@[^\s@]+\.[^\s@]+$";
            if (!Regex.IsMatch(email, emailPattern))
            {
                throw new ArgumentException("El email no tiene un formato válido");
            }

            // Prevenir inyecciones de headers SMTP
            if (email.Contains("\n") || email.Contains("\r"))
            {
                throw new ArgumentException("El email contiene caracteres inválidos");
            }

            return email;
        }

        /// <summary>
        /// Valida una contraseña según políticas de seguridad
        /// </summary>
        /// <param name="password">Contraseña a validar</param>
        /// <returns>true si la contraseña es válida, false en caso contrario</returns>
        public static bool ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("La contraseña no puede estar vacía");
            }

            if (password.Length < 8)
            {
                throw new ArgumentException("La contraseña debe tener al menos 8 caracteres");
            }

            if (password.Length > 128)
            {
                throw new ArgumentException("La contraseña no puede exceder 128 caracteres");
            }

            // Verificar que contenga mayúsculas
            if (!Regex.IsMatch(password, @"[A-Z]"))
            {
                throw new ArgumentException("La contraseña debe contener al menos una mayúscula");
            }

            // Verificar que contenga minúsculas
            if (!Regex.IsMatch(password, @"[a-z]"))
            {
                throw new ArgumentException("La contraseña debe contener al menos una minúscula");
            }

            // Verificar que contenga números
            if (!Regex.IsMatch(password, @"[0-9]"))
            {
                throw new ArgumentException("La contraseña debe contener al menos un número");
            }

            // Verificar que contenga caracteres especiales
            if (!Regex.IsMatch(password, @"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]"))
            {
                throw new ArgumentException("La contraseña debe contener al menos un carácter especial");
            }

            return true;
        }

        /// <summary>
        /// Sanitiza texto para prevenir XSS
        /// Codifica caracteres especiales HTML
        /// </summary>
        /// <param name="input">Texto a sanitizar</param>
        /// <returns>Texto sanitizado</returns>
        public static string SanitizeForHTML(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            // Usar HttpUtility para codificar caracteres HTML especiales
            return HttpUtility.HtmlEncode(input);
        }

        /// <summary>
        /// Sanitiza texto para prevenir SQL Injection
        /// NOTA: El mejor método es usar consultas parametrizadas,
        /// este método es una capa adicional de protección
        /// </summary>
        /// <param name="input">Texto a sanitizar</param>
        /// <returns>Texto sanitizado</returns>
        public static string SanitizeForSQL(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            // Reemplazar comillas simples por dos comillas simples (escape SQL estándar)
            input = input.Replace("'", "''");

            // Remover caracteres de control peligrosos
            input = Regex.Replace(input, @"[\x00-\x1f\x7f]", "");

            return input;
        }

        /// <summary>
        /// Valida que una entrada sea solo numérica
        /// </summary>
        /// <param name="input">Entrada a validar</param>
        /// <returns>true si es numérica, false en caso contrario</returns>
        public static bool IsNumeric(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }

            return Regex.IsMatch(input, @"^[0-9]+$");
        }

        /// <summary>
        /// Valida que una entrada sea solo alfanumérica
        /// </summary>
        /// <param name="input">Entrada a validar</param>
        /// <returns>true si es alfanumérica, false en caso contrario</returns>
        public static bool IsAlphaNumeric(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }

            return Regex.IsMatch(input, @"^[a-zA-Z0-9]+$");
        }

        /// <summary>
        /// Valida la longitud de una cadena
        /// </summary>
        /// <param name="input">Cadena a validar</param>
        /// <param name="minLength">Longitud mínima permitida</param>
        /// <param name="maxLength">Longitud máxima permitida</param>
        /// <returns>true si la longitud es válida, false en caso contrario</returns>
        public static bool ValidateLength(string input, int minLength, int maxLength)
        {
            if (input == null)
            {
                return minLength == 0;
            }

            return input.Length >= minLength && input.Length <= maxLength;
        }

        /// <summary>
        /// Detección de intentos de SQL Injection
        /// </summary>
        /// <param name="input">Entrada a analizar</param>
        /// <returns>true si se detecta un patrón sospechoso, false en caso contrario</returns>
        public static bool DetectSQLInjectionAttempt(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return false;
            }

            // Patrones comunes de SQL Injection
            string[] sqlPatterns = new string[]
            {
                @"(\b(UNION|SELECT|INSERT|UPDATE|DELETE|DROP|CREATE|ALTER|EXEC|EXECUTE)\b)",
                @"(--|#|/\*|\*/)",
                @"'?\s*(OR|AND)\s*'?[^']*'?\s*=\s*'?[^']*'?",
                @"(\bOR\b.*=.*)",
                @"(;\s*DROP\b)",
                @"(1\s*=\s*1)",
                @"('\s*OR\s*'1'\s*=\s*'1)"
            };

            foreach (string pattern in sqlPatterns)
            {
                if (Regex.IsMatch(input, pattern, RegexOptions.IgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Detección de intentos de XSS
        /// </summary>
        /// <param name="input">Entrada a analizar</param>
        /// <returns>true si se detecta un patrón sospechoso, false en caso contrario</returns>
        public static bool DetectXSSAttempt(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return false;
            }

            // Patrones comunes de XSS
            string[] xssPatterns = new string[]
            {
                @"<\s*script[^>]*>",
                @"javascript\s*:",
                @"on\w+\s*=",
                @"<\s*iframe",
                @"<\s*object",
                @"<\s*embed",
                @"<\s*applet",
                @"<\s*meta",
                @"<\s*link",
                @"<\s*style"
            };

            foreach (string pattern in xssPatterns)
            {
                if (Regex.IsMatch(input, pattern, RegexOptions.IgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
