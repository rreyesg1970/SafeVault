# SafeVault - Aplicación Web Segura

## Descripción General

SafeVault es una aplicación web diseñada para gestionar datos sensibles de forma segura, incluyendo credenciales de usuario y registros financieros. Esta aplicación implementa prácticas modernas de codificación segura para protegerse contra vulnerabilidades comunes como SQL Injection y Cross-Site Scripting (XSS).

## Estructura del Proyecto

```
SafeVault/
├── Web/                          # Frontend HTML y JavaScript
│   ├── webform.html             # Formulario de registro seguro
│   └── validation.js            # Validación de entrada en cliente
├── Database/                     # Scripts y esquema de base de datos
│   └── database.sql             # Definición de tablas y índices
├── Services/                     # Lógica de negocio segura
│   ├── InputValidator.cs        # Validación y sanitización de entrada
│   └── DatabaseManager.cs       # Acceso seguro a base de datos
├── Models/                       # Modelos de datos
│   └── User.cs                  # Clases de entidad
├── Tests/                        # Pruebas unitarias
│   ├── TestInputValidation.cs   # Pruebas de validación
│   ├── TestSQLInjection.cs      # Pruebas de SQL Injection
│   └── TestXSSVulnerabilities.cs # Pruebas de XSS
├── SafeVault.csproj            # Configuración del proyecto
└── appsettings.json            # Configuración de aplicación
```

## Características de Seguridad Implementadas

### 1. Validación de Entrada Segura

- **Username**: Solo permite caracteres alfanuméricos, guiones y guiones bajos
- **Email**: Validación de formato de correo electrónico
- **Password**: Requisitos de contraseña fuerte (mayúsculas, minúsculas, números, caracteres especiales)

```csharp
// Ejemplo de uso
string validUsername = InputValidator.ValidateUsername("juan_perez");
string validEmail = InputValidator.ValidateEmail("user@example.com");
bool isValidPassword = InputValidator.ValidatePassword("SecurePass123!@#");
```

### 2. Prevención de SQL Injection

Se utilizan **consultas parametrizadas** para todas las operaciones de base de datos:

```csharp
// ✅ SEGURO - Usando parámetros
using (SqlCommand command = new SqlCommand(query, _connection))
{
    command.Parameters.AddWithValue("@Username", username);
    command.Parameters.AddWithValue("@Email", email);
    command.ExecuteNonQuery();
}

// ❌ INSEGURO - Concatenación de strings (NUNCA HACER)
string unsafeQuery = $"INSERT INTO Users VALUES ('{username}', '{email}')";
```

### 3. Prevención de XSS (Cross-Site Scripting)

- **Codificación HTML**: Convierte caracteres especiales a entidades HTML
- **Detección de patrones**: Identifica intentos comunes de XSS

```csharp
// Sanitizar entrada antes de mostrar en HTML
string userInput = "<script>alert('XSS')</script>";
string sanitized = InputValidator.SanitizeForHTML(userInput);
// Resultado: &lt;script&gt;alert('XSS')&lt;/script&gt;
```

### 4. Hashing Seguro de Contraseñas

Se utiliza PBKDF2 con SHA256 para hashear contraseñas:

```csharp
byte[] salt = Encoding.UTF8.GetBytes(DatabaseManager.GenerateSalt());
string hashedPassword = DatabaseManager.HashPassword("MyPassword123!@#", salt);
```

### 5. Auditoría y Logging

- Registro de intentos de login (exitosos y fallidos)
- Tracking de cambios en datos sensibles
- Información de IP y User Agent

## Cómo Ejecutar las Pruebas

### Requisitos Previos

- .NET 6.0 o superior
- Visual Studio 2022 o VS Code
- SQL Server (para pruebas de integración)

### Ejecutar Pruebas desde Terminal

```bash
cd D:\Desktop\ConsoleApp\SafeVault

# Restaurar dependencias
dotnet restore

# Ejecutar todas las pruebas
dotnet test

# Ejecutar pruebas específicas
dotnet test --filter TestInputValidation
dotnet test --filter TestSQLInjection
dotnet test --filter TestXSSVulnerabilities

# Ejecutar con información detallada
dotnet test --verbosity detailed
```

### Ejecutar Pruebas desde Visual Studio

1. Abrir el Test Explorer (Test > Test Explorer)
2. Seleccionar las pruebas a ejecutar
3. Hacer clic en "Run" o "Run All Tests"

## Ejemplos de Pruebas Incluidas

### Pruebas de Validación de Entrada

```
✓ TestValidUsername_ValidInput
✓ TestValidEmail_ValidFormat
✓ TestValidPassword_StrongPassword
✓ TestInvalidUsername_WithSpecialCharacters
✓ TestInvalidEmail_MissingAt
```

### Pruebas de SQL Injection

```
✓ TestDetectSQLInjection_BasicUnionSelect
✓ TestDetectSQLInjection_DropTable
✓ TestDetectSQLInjection_OrEqualsOne
✓ TestSQLInjection_Scenario1_UnauthorizedAccess
```

### Pruebas de XSS

```
✓ TestDetectXSS_SimpleScriptTag
✓ TestDetectXSS_OnErrorEventHandler
✓ TestDetectXSS_JavascriptProtocolURL
✓ TestXSSScenario1_CommentInjection
```

## Configuración de Base de Datos

### Crear la Base de Datos

```sql
-- Ejecutar el script database.sql
-- Esto creará las tablas Users, LoginAttempts y AuditLog
```

### Actualizar Connection String

Modificar `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=your-server;Database=SafeVault;User Id=sa;Password=your-password;"
  }
}
```

## Mejores Prácticas de Seguridad Implementadas

### ✅ Validación en Servidor

Todas las entradas se validan en el servidor, no solo en el cliente:

```csharp
// Validación en client (bonus)
document.getElementById('form').addEventListener('submit', (e) => {
    // Validación JavaScript aquí
});

// Validación OBLIGATORIA en servidor
[HttpPost]
public IActionResult Register(string username, string email, string password)
{
    string validUsername = InputValidator.ValidateUsername(username);
    string validEmail = InputValidator.ValidateEmail(email);
    InputValidator.ValidatePassword(password);
    // ...
}
```

### ✅ Principio del Menor Privilegio

- Base de datos con usuario de aplicación con permisos limitados
- Roles específicos para diferentes operaciones

### ✅ Encriptación

- Contraseñas hasheadas con salt (nunca en texto plano)
- Datos sensibles protegidos en tránsito (HTTPS)

### ✅ Defensa en Profundidad

- Múltiples capas de protección
- Validación + Sanitización + Detección

## Escenarios de Ataque Probados

### SQL Injection

Intento de ataque:
```sql
' UNION SELECT * FROM Users --
'; DROP TABLE Users; --
' OR '1'='1
```

**Resultado**: ✅ Detectado y bloqueado por validación

### XSS (Cross-Site Scripting)

Intento de ataque:
```html
<script>alert('XSS')</script>
<img src=x onerror=alert('XSS')>
javascript:alert('XSS')
```

**Resultado**: ✅ Detectado y sanitizado

## Problemas Conocidos y Limitaciones

1. Las pruebas unitarias actuales no requieren SQL Server en vivo
2. Las pruebas de integración pueden necesitar ajustes de conexión
3. El formulario HTML es básico, sin estilos avanzados

## Próximos Pasos (Activity 2 y 3)

- Implementar autenticación segura (OAuth, JWT)
- Agregar autorización basada en roles (RBAC)
- Implementar 2FA (Two-Factor Authentication)
- Agregar HTTPS/TLS
- Rate limiting y protección contra DDoS

## Recursos de Referencia

- [OWASP Top 10](https://owasp.org/www-project-top-ten/)
- [Microsoft Security Best Practices](https://docs.microsoft.com/en-us/security/)
- [NIST Cybersecurity Framework](https://www.nist.gov/cyberframework)

## Licencia

MIT License - Ver LICENSE.txt

## Contacto

Para reportar vulnerabilidades, favor contactar al equipo de seguridad.

---

**Última actualización**: Enero 2026
**Versión**: 1.0.0
