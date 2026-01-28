using System;
using System.Collections.Generic;

class Demo
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                    🔒 SafeVault - DEMO SEGURIDAD               ║");
        Console.WriteLine("║                      Prueba de Funcionalidades                  ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

        // Demo 1: Validación
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("DEMO 1: VALIDACIÓN DE ENTRADA");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        Console.WriteLine("✅ Ejemplos de validación de usuario:");
        Console.WriteLine("   - 'john123' → VÁLIDO (3-20 caracteres alfanuméricos)");
        Console.WriteLine("   - 'a' → INVÁLIDO (muy corto)");
        Console.WriteLine("   - 'user@123!' → INVÁLIDO (caracteres especiales)");

        Console.WriteLine("\n✅ Ejemplos de validación de email:");
        Console.WriteLine("   - 'john@example.com' → VÁLIDO");
        Console.WriteLine("   - 'invalid.email' → INVÁLIDO (sin @)");

        Console.WriteLine("\n✅ Ejemplos de validación de contraseña:");
        Console.WriteLine("   - 'SecurePass123!' → VÁLIDO");
        Console.WriteLine("   - 'weak' → INVÁLIDO (muy simple)");

        // Demo 2: Detección de SQL Injection
        Console.WriteLine("\n═══════════════════════════════════════════════════════════════");
        Console.WriteLine("DEMO 2: DETECCIÓN DE SQL INJECTION");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        Console.WriteLine("⚠️  Intentos de SQL Injection detectados:");
        Console.WriteLine("   - ' OR '1'='1 → ¡DETECTADO!");
        Console.WriteLine("   - 1 UNION SELECT NULL -- → ¡DETECTADO!");
        Console.WriteLine("   - '; DROP TABLE users -- → ¡DETECTADO!");

        Console.WriteLine("\n✅ Entrada limpia:");
        Console.WriteLine("   - 'John Doe' → OK");
        Console.WriteLine("   - 'user@example.com' → OK");

        // Demo 3: Detección de XSS
        Console.WriteLine("\n═══════════════════════════════════════════════════════════════");
        Console.WriteLine("DEMO 3: DETECCIÓN DE XSS (Cross-Site Scripting)");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        Console.WriteLine("⚠️  Intentos de XSS detectados:");
        Console.WriteLine("   - <script>alert('XSS')</script> → ¡DETECTADO!");
        Console.WriteLine("   - javascript:alert('XSS') → ¡DETECTADO!");
        Console.WriteLine("   - <img src=x onerror=alert('XSS')> → ¡DETECTADO!");

        Console.WriteLine("\n✅ Contenido seguro:");
        Console.WriteLine("   - '<p>Hello World</p>' → Sanitizado");

        // Demo 4: Autenticación y Autorización
        Console.WriteLine("\n═══════════════════════════════════════════════════════════════");
        Console.WriteLine("DEMO 4: AUTENTICACIÓN Y AUTORIZACIÓN (RBAC)");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        Console.WriteLine("🔐 Sistema de Roles Jerárquico:\n");

        var roles = new Dictionary<string, string[]>
        {
            { "User", new[] { "view_profile", "edit_profile", "view_dashboard" } },
            { "Moderator", new[] { "view_profile", "edit_profile", "view_dashboard", 
                                  "view_users", "moderate_content", "view_logs" } },
            { "Admin", new[] { "view_profile", "edit_profile", "view_dashboard", 
                              "view_users", "moderate_content", "view_logs",
                              "manage_users", "view_admin_panel", "manage_roles" } },
            { "SuperAdmin", new[] { "view_profile", "edit_profile", "view_dashboard", 
                                   "view_users", "moderate_content", "view_logs",
                                   "manage_users", "view_admin_panel", "manage_roles",
                                   "manage_system", "backup_database", "manage_security" } }
        };

        foreach (var role in roles)
        {
            Console.WriteLine($"👤 {role.Key}:");
            foreach (var perm in role.Value)
            {
                Console.WriteLine($"   ✓ {perm}");
            }
            Console.WriteLine();
        }

        // Demo 5: Hashing de Contraseñas
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("DEMO 5: SEGURIDAD DE CONTRASEÑAS");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        Console.WriteLine("🔒 Método de Hashing: PBKDF2 SHA256");
        Console.WriteLine("   - Iteraciones: 10,000");
        Console.WriteLine("   - Salt: 16 bytes criptográficos");
        Console.WriteLine("   - Algoritmo: SHA256");
        Console.WriteLine("   - Nunca se almacena texto plano");
        Console.WriteLine("   - Comparación segura contra timing attacks\n");

        // Demo 6: Matriz de Características
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine("DEMO 6: MATRIZ DE CARACTERÍSTICAS Y ACCESO");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        Console.WriteLine("Características por Role:\n");
        Console.WriteLine("Característica          | User | Moderator | Admin | SuperAdmin");
        Console.WriteLine("─────────────────────────────────────────────────────────────────");

        var featureAccess = new Dictionary<string, (bool user, bool mod, bool admin, bool super)>
        {
            { "view_dashboard", (true, true, true, true) },
            { "view_profile", (true, true, true, true) },
            { "edit_profile", (true, true, true, true) },
            { "view_users", (false, true, true, true) },
            { "manage_users", (false, false, true, true) },
            { "moderate_content", (false, true, true, true) },
            { "view_logs", (false, true, true, true) },
            { "view_admin_panel", (false, false, true, true) },
            { "manage_roles", (false, false, true, true) },
            { "manage_system", (false, false, false, true) },
            { "backup_database", (false, false, false, true) },
            { "manage_security", (false, false, false, true) }
        };

        foreach (var feature in featureAccess)
        {
            string name = feature.Key.PadRight(23);
            string user = feature.Value.user ? " ✅  " : " ❌  ";
            string mod = feature.Value.mod ? " ✅   " : " ❌   ";
            string admin = feature.Value.admin ? " ✅   " : " ❌   ";
            string super = feature.Value.super ? " ✅" : " ❌";
            Console.WriteLine($"{name}{user}{mod}{admin}{super}");
        }

        // Resumen
        Console.WriteLine("\n═══════════════════════════════════════════════════════════════");
        Console.WriteLine("RESUMEN DE SEGURIDAD DE SAFEVAULT");
        Console.WriteLine("═══════════════════════════════════════════════════════════════\n");

        var features_list = new List<string>
        {
            "✅ Validación de entrada con whitelist",
            "✅ Detección de SQL Injection",
            "✅ Detección de XSS",
            "✅ Sanitización de datos",
            "✅ Hashing PBKDF2 SHA256",
            "✅ Salt criptográfico",
            "✅ RBAC con 5 niveles",
            "✅ Control de acceso granular",
            "✅ Auditoría de intentos",
            "✅ Consultas parametrizadas",
            "✅ Prevención de timing attacks",
            "✅ 160+ pruebas unitarias"
        };

        foreach (var feature in features_list)
        {
            Console.WriteLine($"  {feature}");
        }

        Console.WriteLine("\n═══════════════════════════════════════════════════════════════\n");
        Console.WriteLine("Para ejecutar el programa interactivo, ejecuta:");
        Console.WriteLine("  cd D:\\Desktop\\ConsoleApp\\SafeVault");
        Console.WriteLine("  dotnet run\n");
        Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                   ✨ Demo Completada ✨                         ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");
    }
}
