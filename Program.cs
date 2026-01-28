using System;
using SafeVault.Services;
using SafeVault.Models;

namespace SafeVault
{
    class Program
    {
        private static readonly InputValidator validator = new();
        private static DatabaseManager? databaseManager;
        private static AuthenticationService? authenticationService;
        private static AuthorizationService? authorizationService;
        private static bool isAuthenticated = false;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            // Inicializar servicios de base de datos
            try
            {
                databaseManager = new DatabaseManager("Data Source=SAFEVAULT;Initial Catalog=SafeVault;Integrated Security=True;");
                authenticationService = new AuthenticationService(databaseManager);
                authorizationService = new AuthorizationService(authenticationService);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️  No se pudo conectar a la base de datos: {ex.Message}");
                Console.WriteLine("Se ejecutará en modo demostración...\n");
            }
            
            while (true)
            {
                MostrarMenu();
                string? opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        if (isAuthenticated)
                            ProbarValidacionUsuario();
                        else
                            MostrarSinAutenticacion();
                        break;
                    case "2":
                        if (isAuthenticated)
                            ProbarValidacionEmail();
                        else
                            MostrarSinAutenticacion();
                        break;
                    case "3":
                        if (isAuthenticated)
                            ProbarValidacionContrasena();
                        else
                            MostrarSinAutenticacion();
                        break;
                    case "4":
                        if (isAuthenticated)
                            ProbarDeteccionSQLInjection();
                        else
                            MostrarSinAutenticacion();
                        break;
                    case "5":
                        if (isAuthenticated)
                            ProbarDeteccionXSS();
                        else
                            MostrarSinAutenticacion();
                        break;
                    case "6":
                        if (isAuthenticated)
                            ProbarSanitizacion();
                        else
                            MostrarSinAutenticacion();
                        break;
                    case "7":
                        ProbarAutenticacion();
                        break;
                    case "8":
                        if (isAuthenticated)
                            MostrarPermisos();
                        else
                            MostrarSinAutenticacion();
                        break;
                    case "9":
                        if (isAuthenticated)
                            MostrarAccesoFeatures();
                        else
                            MostrarSinAutenticacion();
                        break;
                    case "10":
                        RegistrarNuevoUsuario();
                        break;
                    case "11":
                        ProbarLogout();
                        break;
                    case "12":
                        Console.WriteLine("\n✨ ¡Hasta luego! Seguridad primero.\n");
                        databaseManager?.Dispose();
                        return;
                    default:
                        Console.WriteLine("\n❌ Opción no válida. Intenta de nuevo.\n");
                        break;
                }
            }
        }

        static void MostrarMenu()
        {
            try
            {
                Console.Clear();
            }
            catch
            {
                // En algunos entornos no interactivos, Clear puede fallar
                Console.WriteLine("\n" + new string('=', 62));
            }
            string userInfo = isAuthenticated && authenticationService?.GetCurrentUser() != null
                ? $" [{authenticationService.GetCurrentUser()?.Username} - {authenticationService.GetCurrentUser()?.Role}]"
                : " [No autenticado]";
            
            Console.WriteLine(@"
╔════════════════════════════════════════════════════════════════╗
║                    🔒 SafeVault Security Demo                  ║
║              Prueba las Funciones de Seguridad                  ║
║" + userInfo.PadRight(62) + @"║
╚════════════════════════════════════════════════════════════════╝

VALIDACIÓN Y DETECCIÓN (requiere autenticación):
1. ✓ Validar Usuario
2. ✓ Validar Email
3. ✓ Validar Contraseña
4. 🚨 Detectar SQL Injection
5. 🚨 Detectar XSS
6. 🧹 Sanitizar Entrada

AUTENTICACIÓN Y AUTORIZACIÓN:
7. 🔑 Login / Autenticación
8. 👤 Ver Permisos (requiere autenticación)
9. 🛡️  Ver Acceso a Features (requiere autenticación)
10. ✍️  Registrar Nuevo Usuario
11. 🚪 Logout

12. Salir

Selecciona una opción (1-12): ");
        }

        static void MostrarSinAutenticacion()
        {
            try
            {
                Console.Clear();
            }
            catch { }
            Console.WriteLine("\n🔐 ACCESO DENEGADO");
            Console.WriteLine("Esta opción requiere autenticación. Por favor, inicia sesión primero.");
            Console.WriteLine("\n¿Deseas ir al login? (Opción 7 en el menú principal)\n");
            EsperaParaContinuar();
        }

        static void ProbarAutenticacion()
        {
            try
            {
                Console.Clear();
            }
            catch { }
            Console.WriteLine("\n🔑 AUTENTICACIÓN DE USUARIO\n");
            
            if (isAuthenticated)
            {
                var currentUser = authenticationService?.GetCurrentUser();
                Console.WriteLine($"✅ Ya estás autenticado como: {currentUser?.Username} ({currentUser?.Role})");
            }
            else
            {
                Console.WriteLine("Ingresa tu nombre de usuario:");
                string? username = Console.ReadLine();
                
                Console.WriteLine("Ingresa tu contraseña:");
                string? password = Console.ReadLine();
                
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    Console.WriteLine("\n❌ Nombre de usuario o contraseña vacíos");
                }
                else
                {
                    if (authenticationService != null)
                    {
                        bool resultado = authenticationService.AuthenticateUser(username, password);
                        if (resultado)
                        {
                            isAuthenticated = true;
                            var user = authenticationService.GetCurrentUser();
                            Console.WriteLine($"\n✅ Bienvenido {user?.Username}!");
                            Console.WriteLine($"   Rol: {user?.Role}");
                            Console.WriteLine($"   Email: {user?.Email}");
                        }
                        else
                        {
                            // Intentar autenticar con usuarios de demo
                            var demoUser = DatabaseManager.GetDemoUser(username);
                            if (demoUser != null)
                            {
                                // Verificar contraseña contra el hash almacenado
                                byte[] saltBytes = Convert.FromBase64String(demoUser.PasswordSalt ?? "");
                                string inputHash = DatabaseManager.HashPassword(password, saltBytes);
                                
                                if (inputHash == demoUser.PasswordHash)
                                {
                                    isAuthenticated = true;
                                    Console.WriteLine($"\n✅ Bienvenido {demoUser.Username}!");
                                    Console.WriteLine($"   Rol: {demoUser.Role}");
                                    Console.WriteLine($"   Email: {demoUser.Email}");
                                    Console.WriteLine("   📋 Modo demostración (datos de demo_users.json)");
                                }
                                else
                                {
                                    Console.WriteLine("\n❌ Credenciales inválidas. Intenta de nuevo.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("\n❌ Credenciales inválidas. Intenta de nuevo.");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("\n⚠️  Base de datos no disponible. Intenta con usuarios de demostración...");
                        
                        // Intentar autenticar con usuarios de demo
                        var demoUser = DatabaseManager.GetDemoUser(username);
                        if (demoUser != null)
                        {
                            // Verificar contraseña contra el hash almacenado
                            byte[] saltBytes = Convert.FromBase64String(demoUser.PasswordSalt ?? "");
                            string inputHash = DatabaseManager.HashPassword(password, saltBytes);
                            
                            if (inputHash == demoUser.PasswordHash)
                            {
                                isAuthenticated = true;
                                Console.WriteLine($"\n✅ Demostración: Usuario '{username}' autenticado exitosamente");
                                Console.WriteLine($"   Email: {demoUser.Email}");
                                Console.WriteLine($"   Rol: USER");
                                Console.WriteLine("   📋 Datos cargados de demo_users.json");
                            }
                            else
                            {
                                Console.WriteLine("\n❌ Credenciales inválidas. Intenta de nuevo.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("\n❌ Usuario no encontrado en demostración. Primero registra con opción 10.");
                        }
                    }
                }
            }
            
            EsperaParaContinuar();
        }

        static void ProbarLogout()
        {
            try
            {
                Console.Clear();
            }
            catch { }
            Console.WriteLine("\n🚪 LOGOUT\n");
            
            if (isAuthenticated)
            {
                var username = authenticationService?.GetCurrentUser()?.Username;
                authenticationService?.Logout();
                isAuthenticated = false;
                Console.WriteLine($"✅ Has cerrado sesión. ¡Hasta pronto {username}!");
            }
            else
            {
                Console.WriteLine("❌ No hay sesión activa para cerrar.");
            }
            
            EsperaParaContinuar();
        }

        static void RegistrarNuevoUsuario()
        {
            try
            {
                Console.Clear();
            }
            catch { }
            Console.WriteLine("\n✍️  REGISTRO DE NUEVO USUARIO\n");
            
            Console.WriteLine("Ingresa un nombre de usuario (3-20 caracteres alfanuméricos):");
            string? username = Console.ReadLine();
            
            Console.WriteLine("Ingresa tu email:");
            string? email = Console.ReadLine();
            
            Console.WriteLine("Ingresa una contraseña (mínimo 8 caracteres, mayúscula, minúscula, número, símbolo):");
            string? password = Console.ReadLine();
            
            Console.WriteLine("Confirma la contraseña:");
            string? confirmPassword = Console.ReadLine();
            
            // Validaciones
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || 
                string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                Console.WriteLine("\n❌ Error: Todos los campos son obligatorios");
                EsperaParaContinuar();
                return;
            }
            
            if (password != confirmPassword)
            {
                Console.WriteLine("\n❌ Error: Las contraseñas no coinciden");
                EsperaParaContinuar();
                return;
            }
            
            try
            {
                // Validar entrada
                InputValidator.ValidateUsername(username);
                InputValidator.ValidateEmail(email);
                InputValidator.ValidatePassword(password);
                
                // Detectar ataques
                if (InputValidator.DetectSQLInjectionAttempt(username) || 
                    InputValidator.DetectSQLInjectionAttempt(email))
                {
                    Console.WriteLine("\n❌ Error: Entrada contiene patrones de SQL Injection");
                    EsperaParaContinuar();
                    return;
                }
                
                if (InputValidator.DetectXSSAttempt(username) || 
                    InputValidator.DetectXSSAttempt(email))
                {
                    Console.WriteLine("\n❌ Error: Entrada contiene patrones de XSS");
                    EsperaParaContinuar();
                    return;
                }
                
                if (databaseManager != null)
                {
                    // Generar salt
                    string salt = DatabaseManager.GenerateSalt();
                    byte[] saltBytes = Convert.FromBase64String(salt);
                    
                    // Hashear contraseña
                    string passwordHash = DatabaseManager.HashPassword(password, saltBytes);
                    
                    // Registrar usuario
                    try
                    {
                        int userId = databaseManager.RegisterUser(username, email, passwordHash, salt);
                        
                        if (userId > 0)
                        {
                            Console.WriteLine("\n✅ ¡Usuario registrado exitosamente!");
                            Console.WriteLine($"   ID: {userId}");
                            Console.WriteLine($"   Usuario: {username}");
                            Console.WriteLine($"   Email: {email}");
                            Console.WriteLine("\n🔐 Información de seguridad:");
                            Console.WriteLine("   • Contraseña hasheada con PBKDF2 SHA256");
                            Console.WriteLine("   • Salt criptográfico generado automáticamente");
                            Console.WriteLine("   • 10,000 iteraciones para mayor seguridad");
                            Console.WriteLine("\n👤 Rol asignado: USER (por defecto)");
                        }
                        else
                        {
                            Console.WriteLine("\n❌ Error al registrar el usuario (posiblemente usuario duplicado)");
                        }
                    }
                    catch (InvalidOperationException ex) when (ex.Message.Contains("usuario o email"))
                    {
                        Console.WriteLine("\n❌ Error: El usuario o email ya existe en el sistema");
                    }
                    catch (InvalidOperationException ex)
                    {
                        // Error de BD - mostrar modo demo
                        MostrarRegistroDemo(username, email, password);
                    }
                    catch (Exception ex) when (ex.Message.Contains("conectar"))
                    {
                        // Error de conexión a BD
                        MostrarRegistroDemo(username, email, password);
                    }
                }
                else
                {
                    Console.WriteLine("\n⚠️  Base de datos no disponible. Modo demostración.");
                    Console.WriteLine("\n✅ Usuario de demostración registrado:");
                    Console.WriteLine($"   Usuario: {username}");
                    Console.WriteLine($"   Email: {email}");
                    Console.WriteLine("   Rol: USER");
                    
                    // Mostrar cómo se hashea
                    string demoSalt = DatabaseManager.GenerateSalt();
                    byte[] demoSaltBytes = Convert.FromBase64String(demoSalt);
                    string demoHash = DatabaseManager.HashPassword(password, demoSaltBytes);
                    
                    Console.WriteLine("\n🔐 Datos almacenados en BD (simulado):");
                    Console.WriteLine($"   Salt: {demoSalt}");
                    Console.WriteLine($"   Hash: {demoHash}");
                    Console.WriteLine("\n   ⚠️  IMPORTANTE: Nunca se almacena la contraseña en texto plano");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\n❌ Error de validación: {ex.Message}");
            }
            catch (Exception ex)
            {
                // Mostrar modo demo para cualquier error de BD
                if (ex.Message.Contains("base de datos") || ex.Message.Contains("conectar") || ex.Message.Contains("Connection"))
                {
                    MostrarRegistroDemo(username ?? "", email ?? "", password ?? "");
                }
                else
                {
                    Console.WriteLine($"\n❌ Error: {ex.Message}");
                }
            }
            
            EsperaParaContinuar();
        }

        static void MostrarPermisos()
        {
            try
            {
                Console.Clear();
            }
            catch { }
            Console.WriteLine("\n👤 PERMISOS DEL USUARIO ACTUAL\n");
            
            // Verificar primero si está autenticado (incluyendo modo demo)
            if (!isAuthenticated)
            {
                Console.WriteLine("❌ No autenticado. Por favor, inicia sesión primero.");
                EsperaParaContinuar();
                return;
            }
            
            var currentUser = authenticationService?.GetCurrentUser();
            if (currentUser == null)
            {
                // Autenticado vía demo_users.json, mostrar permisos de usuario por defecto
                Console.WriteLine("Usuario: [Modo Demostración]");
                Console.WriteLine("Rol: USER\n");
                
                Console.WriteLine("Descripción: Rol de usuario estándar con permisos básicos\n");
                Console.WriteLine("Permisos:");
                Console.WriteLine("  ✓ Validar entrada de usuario");
                Console.WriteLine("  ✓ Validar formato de email");
                Console.WriteLine("  ✓ Validar fortaleza de contraseña");
                Console.WriteLine("  ✓ Detectar SQL Injection");
                Console.WriteLine("  ✓ Detectar XSS");
                Console.WriteLine("  ✓ Ver permisos propios");
            }
            else
            {
                Console.WriteLine($"Usuario: {currentUser.Username}");
                Console.WriteLine($"Rol: {currentUser.Role}\n");
                
                var roleInfo = authenticationService?.GetCurrentRoleInfo();
                if (roleInfo != null)
                {
                    Console.WriteLine($"Descripción: {roleInfo.Description}\n");
                    Console.WriteLine("Permisos:");
                    foreach (var permission in roleInfo.Permissions)
                    {
                        Console.WriteLine($"  ✓ {permission}");
                    }
                }
            }
            
            EsperaParaContinuar();
        }

        static void MostrarAccesoFeatures()
        {
            try
            {
                Console.Clear();
            }
            catch { }
            Console.WriteLine("\n🛡️  ACCESO A CARACTERÍSTICAS\n");
            
            // Verificar primero si está autenticado (incluyendo modo demo)
            if (!isAuthenticated)
            {
                Console.WriteLine("❌ No autenticado. Por favor, inicia sesión primero.");
                EsperaParaContinuar();
                return;
            }
            
            var currentUser = authenticationService?.GetCurrentUser();
            if (currentUser == null)
            {
                // Autenticado vía demo_users.json, mostrar características para usuario estándar
                Console.WriteLine("Usuario: [Modo Demostración] (USER)\n");
                
                Console.WriteLine("Características accesibles:");
                Console.WriteLine("  ✅ Validador de Entrada");
                Console.WriteLine("  ✅ Detector de SQL Injection");
                Console.WriteLine("  ✅ Detector de XSS");
                Console.WriteLine("  ✅ Sanitizador de Datos");
                Console.WriteLine("  ✅ Ver Permisos Propios");
                Console.WriteLine("  ❌ Auditoría del Sistema");
                Console.WriteLine("  ❌ Gestión de Usuarios");
                Console.WriteLine("  ❌ Administración de Roles");
            }
            else
            {
                Console.WriteLine($"Usuario: {currentUser.Username} ({currentUser.Role})\n");
                
                var features = authorizationService?.GetAccessibleFeatures();
                if (features != null && features.Count > 0)
                {
                    Console.WriteLine("Características accesibles:");
                    foreach (var feature in features)
                    {
                        string symbol = feature.Value ? "✅" : "❌";
                        Console.WriteLine($"  {symbol} {feature.Key}");
                    }
                }
                else
                {
                    Console.WriteLine("Sin características accesibles.");
                }
            }
            
            EsperaParaContinuar();
        }

        static void ProbarValidacionUsuario()
        {
            try { Console.Clear(); } catch { }
            Console.WriteLine("\n📝 VALIDACIÓN DE USUARIO\n");
            Console.WriteLine("Ingresa un nombre de usuario (3-20 caracteres alfanuméricos):");
            string? usuario = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(usuario))
            {
                Console.WriteLine("❌ Error: Campo vacío\n");
            }
            else
            {
                try
                {
                    string resultado = InputValidator.ValidateUsername(usuario);
                    Console.WriteLine($"\n✅ Usuario válido: {resultado}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"\n❌ Error: {ex.Message}");
                }
            }

            EsperaParaContinuar();
        }

        static void ProbarValidacionEmail()
        {
            try { Console.Clear(); } catch { }
            Console.WriteLine("\n📧 VALIDACIÓN DE EMAIL\n");
            Console.WriteLine("Ingresa un email:");
            string? email = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("❌ Error: Campo vacío\n");
            }
            else
            {
                try
                {
                    string resultado = InputValidator.ValidateEmail(email);
                    Console.WriteLine($"\n✅ Email válido: {resultado}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"\n❌ Error: {ex.Message}");
                }
            }

            EsperaParaContinuar();
        }

        static void ProbarValidacionContrasena()
        {
            try { Console.Clear(); } catch { }
            Console.WriteLine("\n🔑 VALIDACIÓN DE CONTRASEÑA\n");
            Console.WriteLine("Requisitos:");
            Console.WriteLine("  • Mínimo 8 caracteres");
            Console.WriteLine("  • Al menos una mayúscula");
            Console.WriteLine("  • Al menos una minúscula");
            Console.WriteLine("  • Al menos un número");
            Console.WriteLine("  • Al menos un carácter especial (!@#$%^&*)");
            Console.WriteLine("\nIngresa una contraseña:");
            string? contrasena = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(contrasena))
            {
                Console.WriteLine("❌ Error: Campo vacío\n");
            }
            else
            {
                try
                {
                    bool esValida = InputValidator.ValidatePassword(contrasena);
                    Console.WriteLine($"\n✅ Contraseña válida: {esValida}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"\n❌ Error: {ex.Message}");
                }
            }

            EsperaParaContinuar();
        }

        static void ProbarDeteccionSQLInjection()
        {
            try { Console.Clear(); } catch { }
            Console.WriteLine("\n🚨 DETECCIÓN DE SQL INJECTION\n");
            Console.WriteLine("Prueba algunos ejemplos:");
            Console.WriteLine("  • ' OR '1'='1");
            Console.WriteLine("  • 1 UNION SELECT NULL --");
            Console.WriteLine("  • '; DROP TABLE users --");
            Console.WriteLine("\nIngresa texto a analizar:");
            string? entrada = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(entrada))
            {
                Console.WriteLine("❌ Error: Campo vacío\n");
            }
            else
            {
                bool detectado = InputValidator.DetectSQLInjectionAttempt(entrada);
                if (detectado)
                {
                    Console.WriteLine($"\n⚠️  ¡SQL INJECTION DETECTADO!");
                    Console.WriteLine($"   Entrada: {entrada}");
                }
                else
                {
                    Console.WriteLine($"\n✅ No se detectó SQL Injection");
                    Console.WriteLine($"   Entrada: {entrada}");
                }
            }

            EsperaParaContinuar();
        }

        static void ProbarDeteccionXSS()
        {
            try { Console.Clear(); } catch { }
            Console.WriteLine("\n🚨 DETECCIÓN DE XSS (Cross-Site Scripting)\n");
            Console.WriteLine("Prueba algunos ejemplos:");
            Console.WriteLine("  • <script>alert('XSS')</script>");
            Console.WriteLine("  • javascript:alert('XSS')");
            Console.WriteLine("  • <img src=x onerror=alert('XSS')>");
            Console.WriteLine("\nIngresa texto a analizar:");
            string? entrada = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(entrada))
            {
                Console.WriteLine("❌ Error: Campo vacío\n");
            }
            else
            {
                bool detectado = InputValidator.DetectXSSAttempt(entrada);
                if (detectado)
                {
                    Console.WriteLine($"\n⚠️  ¡XSS DETECTADO!");
                    Console.WriteLine($"   Entrada: {entrada}");
                }
                else
                {
                    Console.WriteLine($"\n✅ No se detectó XSS");
                    Console.WriteLine($"   Entrada: {entrada}");
                }
            }

            EsperaParaContinuar();
        }

        static void ProbarSanitizacion()
        {
            try { Console.Clear(); } catch { }
            Console.WriteLine("\n🧹 SANITIZACIÓN DE ENTRADA\n");
            Console.WriteLine("Elige qué sanitizar:");
            Console.WriteLine("  1. Sanitizar para SQL");
            Console.WriteLine("  2. Sanitizar para HTML");
            Console.WriteLine("\nOpción (1-2):");
            string? opcion = Console.ReadLine();

            Console.WriteLine("\nIngresa el texto a sanitizar:");
            string? entrada = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(entrada))
            {
                Console.WriteLine("❌ Error: Campo vacío\n");
            }
            else
            {
                if (opcion == "1")
                {
                    string resultado = InputValidator.SanitizeForSQL(entrada);
                    Console.WriteLine($"\n✅ Sanitizado para SQL:");
                    Console.WriteLine($"   Original: {entrada}");
                    Console.WriteLine($"   Resultado: {resultado}");
                }
                else if (opcion == "2")
                {
                    string resultado = InputValidator.SanitizeForHTML(entrada);
                    Console.WriteLine($"\n✅ Sanitizado para HTML:");
                    Console.WriteLine($"   Original: {entrada}");
                    Console.WriteLine($"   Resultado: {resultado}");
                }
                else
                {
                    Console.WriteLine("❌ Opción no válida\n");
                }
            }

            EsperaParaContinuar();
        }

        static void MostrarRegistroDemo(string username, string email, string password)
        {
            // Mostrar cómo se hashea
            string demoSalt = DatabaseManager.GenerateSalt();
            byte[] demoSaltBytes = Convert.FromBase64String(demoSalt);
            string demoHash = DatabaseManager.HashPassword(password, demoSaltBytes);
            
            Console.WriteLine("\n⚠️  Base de datos no disponible.");
            Console.WriteLine("📋 Modo demostración activado.\n");
            Console.WriteLine("✅ Usuario de demostración registrado:");
            Console.WriteLine($"   Usuario: {username}");
            Console.WriteLine($"   Email: {email}");
            Console.WriteLine("   Rol: USER");
            
            Console.WriteLine("\n🔐 Datos que se almacenarían en BD:");
            Console.WriteLine($"   Salt criptográfico: {demoSalt}");
            Console.WriteLine($"   Hash PBKDF2: {demoHash}");
            
            // Guardar en archivo de demo para poder hacer login después
            DatabaseManager.SaveDemoUser(username, email, demoHash, demoSalt);
            
            Console.WriteLine("\n   ✅ Datos guardados en demo_users.json");
            Console.WriteLine("   ℹ️  Puedes hacer login con estos datos usando opción 7");
            Console.WriteLine("   ℹ️  La contraseña NUNCA se almacena en texto plano");
            Console.WriteLine("   ℹ️  El hash usa PBKDF2 SHA256 con 10,000 iteraciones");
            Console.WriteLine("   ℹ️  El salt es único para cada usuario");
        }

        static void EsperaParaContinuar()
        {
            Console.WriteLine("\nPresiona Enter para continuar...");
            Console.ReadLine();
        }
    }
}
