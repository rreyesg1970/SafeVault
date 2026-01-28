# 🔐 Autenticación y Autorización en SafeVault

## Descripción General

SafeVault implementa un sistema completo de **Autenticación y Autorización** basado en:
- **PBKDF2 SHA256**: Hashing seguro de contraseñas con salt criptográfico
- **RBAC (Role-Based Access Control)**: Control de acceso basado en roles con jerarquía
- **Validación de Credenciales**: Verificación segura de usuario y contraseña
- **Control de Características**: Restricción de acceso a funcionalidades según el rol

## Arquitectura de Seguridad

### 1. Modelo de Roles (RBAC)

SafeVault define 5 niveles de rol jerárquico:

```
SuperAdmin (Nivel 8)
    └─ Acceso a: manage_system, backup_database, manage_security
       + Todos los permisos de Admin

Admin (Nivel 4)
    └─ Acceso a: manage_users, view_admin_panel, manage_roles
       + Todos los permisos de Moderator

Moderator (Nivel 2)
    └─ Acceso a: view_users, moderate_content, view_logs
       + Todos los permisos de User

User (Nivel 1)
    └─ Acceso a: view_profile, edit_profile, view_dashboard

None (Nivel 0)
    └─ Sin permisos
```

### 2. Clase UserRole

Define la enumeración y mapeo de permisos:

```csharp
public enum UserRole 
{
    None = 0,
    User = 1,
    Moderator = 2,
    Admin = 4,
    SuperAdmin = 8
}

public class RolePermission
{
    public UserRole Role { get; set; }
    public string RoleName { get; set; }
    public string[] Permissions { get; set; }
    
    public bool HasPermission(string permission) { }
    public static Dictionary<UserRole, RolePermission> GetRoleDefinitions() { }
}
```

### 3. Clase User

Representa un usuario con información de autenticación y autorización:

```csharp
public class User
{
    public int UserID { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }      // Hash PBKDF2
    public string PasswordSalt { get; set; }      // Salt criptográfico
    public UserRole Role { get; set; }            // RBAC role
    public bool IsActive { get; set; }
    public int FailedLoginAttempts { get; set; }  // Anti-brute force
    public DateTime? LastLogin { get; set; }      // Auditoría
    
    public bool IsLockedOut(int maxAttempts = 5) { }
    public bool IsAdmin() { }
    public bool IsSuperAdmin() { }
}
```

## Servicios de Autenticación y Autorización

### AuthenticationService

Gestiona la autenticación de usuarios y verificación de credenciales.

#### Métodos Principales

```csharp
public class AuthenticationService
{
    // Autenticación
    public bool AuthenticateUser(string username, string password)
    public bool VerifyPassword(string inputPassword, string storedHash, string salt)
    
    // Autorización de permisos
    public bool IsAuthorized(string requiredPermission)
    public bool HasRole(UserRole requiredRole)
    public bool CanAccessFeature(string featureName)
    
    // Información del usuario
    public User? GetCurrentUser()
    public bool IsAuthenticated()
    public string[] GetCurrentUserPermissions()
    public RolePermission? GetCurrentRoleInfo()
    
    // Gestión de sesión
    public void Logout()
}
```

#### Ejemplo de Uso

```csharp
var authService = new AuthenticationService(databaseManager);

// Autenticar usuario
if (authService.AuthenticateUser("john_doe", "SecurePass123!"))
{
    var user = authService.GetCurrentUser();
    Console.WriteLine($"Bienvenido {user.Username}");
    
    // Verificar permisos
    if (authService.IsAuthorized("manage_users"))
    {
        // Acceder a panel de administración
    }
}

// Cerrar sesión
authService.Logout();
```

### AuthorizationService

Controla el acceso a características basado en roles y permisos.

#### Métodos Principales

```csharp
public class AuthorizationService
{
    // Verificación de acceso
    public bool CanAccessFeature(string featureName)
    public bool CanAccessAdminPanel()
    public bool CanManageUsers()
    public bool CanViewLogs()
    public bool CanModerateContent()
    
    // Información de permisos
    public string[] GetRolePermissions(UserRole role)
    public Dictionary<string, bool> GetAccessibleFeatures()
    public Dictionary<string, List<UserRole>> GetFeatureAccessMatrix()
    
    // Validación de roles
    public bool HasMinimumRole(UserRole minimumRole)
    public bool RoleHasPermission(UserRole role, string permission)
}
```

#### Ejemplo de Uso

```csharp
var authzService = new AuthorizationService(authService);

// Verificar acceso a característica
if (authzService.CanAccessAdminPanel())
{
    // Mostrar panel de administración
}

// Obtener matriz de acceso
var matrix = authzService.GetFeatureAccessMatrix();
foreach (var feature in matrix)
{
    Console.WriteLine($"{feature.Key}: {string.Join(", ", feature.Value)}");
}
```

## Hashing Seguro de Contraseñas

### PBKDF2 SHA256

SafeVault utiliza **PBKDF2 (Password-Based Key Derivation Function 2)** para hashear contraseñas:

```csharp
public static string HashPassword(string password, byte[] salt)
{
    // 10,000 iteraciones de PBKDF2 con SHA256
    using (var pbkdf2 = new Rfc2898DeriveBytes(
        password, 
        salt, 
        10000,                    // Iteraciones
        HashAlgorithmName.SHA256))
    {
        byte[] hash = pbkdf2.GetBytes(20);
        return Convert.ToBase64String(hash);
    }
}

public static string GenerateSalt()
{
    // Salt criptográfico de 16 bytes
    byte[] salt = new byte[16];
    using (var rng = RandomNumberGenerator.Create())
    {
        rng.GetBytes(salt);
    }
    return Convert.ToBase64String(salt);
}
```

### Ventajas de PBKDF2

✅ **Iteraciones**: 10,000 iteraciones ralentizan ataques de fuerza bruta
✅ **Salt**: Cada contraseña tiene un salt único y aleatorio
✅ **Hash seguro**: SHA256 es criptográficamente seguro
✅ **Estándar**: Cumple con RFC 2898 y NIST

## Matriz de Características y Acceso

| Característica | User | Moderator | Admin | SuperAdmin |
|---|:---:|:---:|:---:|:---:|
| view_dashboard | ✅ | ✅ | ✅ | ✅ |
| view_profile | ✅ | ✅ | ✅ | ✅ |
| edit_profile | ✅ | ✅ | ✅ | ✅ |
| view_users | ❌ | ✅ | ✅ | ✅ |
| manage_users | ❌ | ❌ | ✅ | ✅ |
| moderate_content | ❌ | ✅ | ✅ | ✅ |
| view_logs | ❌ | ✅ | ✅ | ✅ |
| view_admin_panel | ❌ | ❌ | ✅ | ✅ |
| manage_roles | ❌ | ❌ | ✅ | ✅ |
| manage_system | ❌ | ❌ | ❌ | ✅ |
| backup_database | ❌ | ❌ | ❌ | ✅ |
| manage_security | ❌ | ❌ | ❌ | ✅ |

## Flujo de Autenticación

```
┌─────────────────────────────────────────────────────────┐
│                   Usuario Inicial                        │
│         (Sin autenticación, Rol = None)                  │
└────────────────────┬────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────┐
│         1. Ingresa username y password                   │
│            Validación de entrada                         │
└────────────────────┬────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────┐
│    2. Busca usuario en base de datos por username       │
│       [Consulta parametrizada - Previene SQL Injection] │
└────────────────────┬────────────────────────────────────┘
                     │
        ┌────────────┴────────────┐
        │ ¿Usuario                │
        │ encontrado?             │
        └────────────┬────────────┘
                     │
         ┌───────────┴───────────┐
         │ SI                    │ NO
         ▼                       ▼
    ┌────────────┐          ┌───────────┐
    │ Verificar  │          │ Fallo de  │
    │ contraseña │          │ aut.      │
    │ PBKDF2     │          │ Registrar │
    │ Salt + Hash│          │ intento   │
    └──────┬─────┘          └───────────┘
           │
    ┌──────┴─────┐
    │ ¿Correcta? │
    └──────┬─────┘
           │
    ┌──────┴──────┐
    │ SI          │ NO
    ▼             ▼
┌──────────┐  ┌──────────┐
│ Éxito    │  │ Fallo    │
│ Obtener  │  │ Incre-   │
│ Rol      │  │ mentar   │
│ Asignar  │  │ intentos │
│ Permisos │  │ fallidos │
└────┬─────┘  └──────────┘
     │
     ▼
┌─────────────────────────────────────────────────────────┐
│         3. Sesión autenticada establecida               │
│            - Usuario autenticado                         │
│            - Rol asignado (User/Moderator/Admin/etc)    │
│            - Permisos disponibles                        │
└─────────────────────────────────────────────────────────┘
```

## Flujo de Autorización

```
┌─────────────────────────────────────────────────────────┐
│   Usuario solicita acceso a característica/recurso       │
└────────────────────┬────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────┐
│    ¿Está autenticado el usuario?                        │
└────────────┬──────────────────────────┬─────────────────┘
             │                          │
          NO│                        SI│
             │                          │
             ▼                          ▼
        ┌─────────┐         ┌──────────────────┐
        │ ACCESO  │         │ Obtener rol      │
        │ NEGADO  │         │ del usuario      │
        └─────────┘         └────────┬─────────┘
                                     │
                                     ▼
                         ┌──────────────────────┐
                         │ Obtener definición   │
                         │ de rol y permisos    │
                         └────────┬─────────────┘
                                  │
                                  ▼
                         ┌──────────────────────┐
                         │ ¿Usuario tiene todos │
                         │ los permisos requis? │
                         └────────┬─────────────┘
                                  │
                       ┌──────────┴──────────┐
                       │                     │
                      SI                    NO
                       │                     │
                       ▼                     ▼
                   ┌───────┐            ┌─────────┐
                   │ ACCESO│            │ ACCESO  │
                   │OTORGADO           │ NEGADO  │
                   └───────┘            └─────────┘
```

## Pruebas Unitarias

SafeVault incluye suites de pruebas completas para autenticación y autorización:

### TestAuthenticationService

```csharp
[TestFixture]
public class TestAuthenticationService
{
    // Casos de prueba:
    // ✓ Autenticación exitosa con credenciales válidas
    // ✓ Autenticación fallida con contraseña incorrecta
    // ✓ Autenticación fallida con usuario inexistente
    // ✓ Verificación de contraseña correcta
    // ✓ Verificación de contraseña incorrecta
    // ✓ Usuario autorizado con permiso específico
    // ✓ Logout limpia la sesión
    // ... y más (30+ pruebas)
}
```

### TestAuthorizationService

```csharp
[TestFixture]
public class TestAuthorizationService
{
    // Casos de prueba:
    // ✓ Usuario no autenticado no puede acceder
    // ✓ Acceso al panel de administración
    // ✓ Control de permisos por rol
    // ✓ Matriz de características
    // ✓ Jerarquía de roles
    // ✓ Herencia de permisos
    // ... y más (40+ pruebas)
}
```

## Ejemplo Práctico Completo

```csharp
// 1. Inicializar servicios
var dbManager = new DatabaseManager(connectionString);
var authService = new AuthenticationService(dbManager);
var authzService = new AuthorizationService(authService);

// 2. Autenticar usuario
if (authService.AuthenticateUser("admin_user", "AdminPass123!"))
{
    var user = authService.GetCurrentUser();
    Console.WriteLine($"✅ Autenticado como: {user.Username} ({user.Role})");
    
    // 3. Verificar permisos
    if (authzService.CanAccessAdminPanel())
    {
        Console.WriteLine("✅ Puede acceder al panel de administración");
        
        if (authzService.CanManageUsers())
        {
            // Ejecutar operaciones administrativas
            ManageUsers();
        }
    }
    
    // 4. Obtener información de acceso
    var accessibleFeatures = authzService.GetAccessibleFeatures();
    foreach (var feature in accessibleFeatures.Where(f => f.Value))
    {
        Console.WriteLine($"  ✓ {feature.Key}");
    }
    
    // 5. Cerrar sesión
    authService.Logout();
    Console.WriteLine("✅ Sesión cerrada");
}
else
{
    Console.WriteLine("❌ Fallo de autenticación");
}
```

## Mejores Prácticas de Seguridad

### 1. Contraseñas Seguras
- ✅ Requerir contraseñas con mínimo 8 caracteres
- ✅ Incluir mayúsculas, minúsculas, números y símbolos
- ✅ Never store plain text passwords
- ✅ Use salt + hash (PBKDF2)

### 2. Control de Acceso
- ✅ Implementar RBAC
- ✅ Verificar permisos en cada operación
- ✅ No confiar solo en cliente-side validation
- ✅ Registrar accesos denegados

### 3. Seguridad de Sesión
- ✅ Timeout de sesión
- ✅ Logout limpia credenciales
- ✅ HTTPS para transmisión de credenciales
- ✅ CSRF protection

### 4. Protección contra Ataques
- ✅ Rate limiting en login
- ✅ Account lockout después de N intentos fallidos
- ✅ SQL injection prevention (consultas parametrizadas)
- ✅ XSS prevention (sanitización)

## Configuración en Base de Datos

### Tabla Users

```sql
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(100) NOT NULL UNIQUE,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(MAX) NOT NULL,      -- Hash PBKDF2
    PasswordSalt NVARCHAR(MAX) NOT NULL,      -- Salt base64
    UserRole INT DEFAULT 1,                   -- Enum value
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETUTCDATE(),
    LastModifiedDate DATETIME DEFAULT GETUTCDATE()
);
```

## Conclusión

SafeVault proporciona un sistema de autenticación y autorización **completo, seguro y escalable** que implementa:

✅ Hashing criptográfico de contraseñas (PBKDF2)
✅ Control de acceso basado en roles (RBAC)
✅ Validación de credenciales segura
✅ Matriz de permisos flexible
✅ Pruebas unitarias exhaustivas
✅ Auditoría y registros de acceso

Todo lo anterior cumple con estándares de seguridad internacionales (OWASP, NIST) y mejores prácticas de la industria.
