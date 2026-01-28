# 💾 Cómo Guardar Usuario y Contraseña en SafeVault

## Resumen Rápido

Para guardar un usuario en SafeVault:

```csharp
// 1. Validar entrada
InputValidator.ValidateUsername(username);
InputValidator.ValidateEmail(email);
InputValidator.ValidatePassword(password);

// 2. Generar salt aleatorio
string salt = DatabaseManager.GenerateSalt();
byte[] saltBytes = Convert.FromBase64String(salt);

// 3. Hashear contraseña
string passwordHash = DatabaseManager.HashPassword(password, saltBytes);

// 4. Guardar en BD
int userId = databaseManager.RegisterUser(username, email, passwordHash, salt);
```

---

## Paso a Paso Detallado

### Paso 1: Validación de Entrada

SafeVault valida todos los datos antes de guardarlos:

```csharp
// Validar usuario (3-20 caracteres alfanuméricos)
InputValidator.ValidateUsername("john_doe");  // ✅ OK
InputValidator.ValidateUsername("a");          // ❌ Muy corto

// Validar email (formato estándar)
InputValidator.ValidateEmail("user@example.com");  // ✅ OK
InputValidator.ValidateEmail("invalid.email");     // ❌ Sin @

// Validar contraseña (requisitos fuertes)
InputValidator.ValidatePassword("SecurePass123!");  // ✅ OK
InputValidator.ValidatePassword("weak");           // ❌ Muy débil
```

**Requisitos de Contraseña:**
- Mínimo 8 caracteres
- Al menos una mayúscula
- Al menos una minúscula
- Al menos un número
- Al menos un carácter especial (!@#$%^&*)

---

### Paso 2: Detección de Ataques

Antes de guardar, se detectan intentos de inyección:

```csharp
// Detectar SQL Injection
if (InputValidator.DetectSQLInjectionAttempt(username))
{
    throw new Exception("SQL Injection detectado!");
}

// Detectar XSS
if (InputValidator.DetectXSSAttempt(email))
{
    throw new Exception("XSS detectado!");
}
```

---

### Paso 3: Generación de Salt

Se crea un salt criptográfico único de 16 bytes:

```csharp
public static string GenerateSalt()
{
    byte[] salt = new byte[16];
    using (var rng = RandomNumberGenerator.Create())
    {
        rng.GetBytes(salt);
    }
    return Convert.ToBase64String(salt);
}

// Ejemplo:
string salt = DatabaseManager.GenerateSalt();
// Resultado: "aBcD1234eFgH5678+/==" (unique cada vez)
```

**¿Por qué salt?**
- ✅ Previene rainbow table attacks
- ✅ Cada contraseña tiene un salt único
- ✅ 2 usuarios con la misma contraseña tendrán hashes diferentes

---

### Paso 4: Hashing de Contraseña con PBKDF2 SHA256

Se hashea la contraseña de forma segura:

```csharp
public static string HashPassword(string password, byte[] salt)
{
    // PBKDF2 - Password-Based Key Derivation Function 2
    using (var pbkdf2 = new Rfc2898DeriveBytes(
        password,
        salt,
        10000,                    // 10,000 iteraciones
        HashAlgorithmName.SHA256))
    {
        byte[] hash = pbkdf2.GetBytes(20);
        return Convert.ToBase64String(hash);
    }
}
```

**Parámetros de PBKDF2:**
- **Iteraciones**: 10,000 (ralentiza ataques de fuerza bruta)
- **Algoritmo**: SHA256 (criptográficamente seguro)
- **Longitud**: 20 bytes (160 bits)
- **Salt**: 16 bytes único por usuario

**Ejemplo de Hash:**
```
Contraseña: "SecurePass123!"
Salt: "aBcD1234eFgH5678+/=="
Hash: "X9Kj2mP7nR4sT6vU8wZ1aB3c5dE7fG9h"
```

---

### Paso 5: Almacenamiento en Base de Datos

Se guardan en la tabla `Users`:

```sql
INSERT INTO Users (Username, Email, PasswordHash, PasswordSalt, CreatedDate, IsActive)
VALUES (@Username, @Email, @PasswordHash, @PasswordSalt, @CreatedDate, @IsActive);
```

**Datos almacenados:**
```
UserID:       1
Username:     john_doe
Email:        john@example.com
PasswordHash: X9Kj2mP7nR4sT6vU8wZ1aB3c5dE7fG9h
PasswordSalt: aBcD1234eFgH5678+/==
CreatedDate:  2026-01-26 10:30:00
IsActive:     1
Role:         1 (User)
```

---

## Flujo Completo de Registro

```
┌─────────────────────────────────────────────┐
│ 1. Usuario ingresa datos:                   │
│    • Username: john_doe                     │
│    • Email: john@example.com                │
│    • Password: SecurePass123!               │
└────────────────┬────────────────────────────┘
                 │
                 ▼
┌─────────────────────────────────────────────┐
│ 2. Validación de entrada                    │
│    ✓ Username: OK (3-20 caracteres)         │
│    ✓ Email: OK (formato correcto)           │
│    ✓ Password: OK (requisitos cumplidos)    │
└────────────────┬────────────────────────────┘
                 │
                 ▼
┌─────────────────────────────────────────────┐
│ 3. Detección de ataques                     │
│    ✓ SQL Injection: NO detectado            │
│    ✓ XSS: NO detectado                      │
└────────────────┬────────────────────────────┘
                 │
                 ▼
┌─────────────────────────────────────────────┐
│ 4. Generar Salt criptográfico               │
│    Salt = "aBcD1234eFgH5678+/=="           │
└────────────────┬────────────────────────────┘
                 │
                 ▼
┌─────────────────────────────────────────────┐
│ 5. Hashear contraseña con PBKDF2            │
│    • 10,000 iteraciones                     │
│    • SHA256 algorithm                       │
│    Hash = "X9Kj2mP7nR4sT6vU8wZ..."         │
└────────────────┬────────────────────────────┘
                 │
                 ▼
┌─────────────────────────────────────────────┐
│ 6. Guardar en Base de Datos                 │
│                                             │
│  INSERT INTO Users:                         │
│  └─ Username: john_doe                      │
│  └─ Email: john@example.com                 │
│  └─ PasswordHash: X9Kj2mP7nR4sT6vU...      │
│  └─ PasswordSalt: aBcD1234eFgH5678+/==     │
│  └─ Role: User (por defecto)                │
└────────────────┬────────────────────────────┘
                 │
                 ▼
┌─────────────────────────────────────────────┐
│ 7. Confirmación                             │
│    ✅ Usuario registrado exitosamente       │
│       ID: 1                                 │
│       Username: john_doe                    │
│       Email: john@example.com               │
└─────────────────────────────────────────────┘
```

---

## Código Completo de Registro

```csharp
public void RegistrarUsuario(string username, string email, string password)
{
    try
    {
        // 1. Validar entrada
        InputValidator.ValidateUsername(username);
        InputValidator.ValidateEmail(email);
        InputValidator.ValidatePassword(password);
        
        // 2. Detectar ataques
        if (InputValidator.DetectSQLInjectionAttempt(username))
            throw new Exception("SQL Injection detectado!");
            
        if (InputValidator.DetectXSSAttempt(email))
            throw new Exception("XSS detectado!");
        
        // 3. Generar salt
        string salt = DatabaseManager.GenerateSalt();
        byte[] saltBytes = Convert.FromBase64String(salt);
        
        // 4. Hashear contraseña
        string passwordHash = DatabaseManager.HashPassword(password, saltBytes);
        
        // 5. Guardar en BD
        int userId = databaseManager.RegisterUser(username, email, passwordHash, salt);
        
        if (userId > 0)
        {
            Console.WriteLine($"✅ Usuario {username} registrado exitosamente!");
            Console.WriteLine($"   ID: {userId}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Error: {ex.Message}");
    }
}
```

---

## Seguridad: Lo Que NUNCA Debes Hacer

❌ **NUNCA almacenar contraseña en texto plano**
```csharp
// ❌ INCORRECTO
INSERT INTO Users VALUES (..., 'SecurePass123!', ...);
```

❌ **NUNCA usar MD5 o SHA1 sin salt**
```csharp
// ❌ INCORRECTO
string hash = SHA1(password);  // Vulnerable a rainbow tables
```

❌ **NUNCA reutilizar el mismo salt**
```csharp
// ❌ INCORRECTO
const string GLOBAL_SALT = "fixed_salt";
```

❌ **NUNCA mostrar contraseña en logs**
```csharp
// ❌ INCORRECTO
Console.WriteLine($"Password: {password}");
Logger.Log($"User: {username}, Pass: {password}");
```

---

## Verificación de Contraseña en Login

Cuando el usuario inicia sesión, se verifica así:

```csharp
public bool VerifyPassword(string inputPassword, string storedHash, string salt)
{
    // 1. Convertir salt de base64
    byte[] saltBytes = Convert.FromBase64String(salt);
    
    // 2. Hashear la contraseña ingresada CON EL MISMO SALT
    var inputHash = DatabaseManager.HashPassword(inputPassword, saltBytes);
    
    // 3. Comparar de forma segura (sin timing attacks)
    return CompareHashes(inputHash, storedHash);
}

private bool CompareHashes(string hash1, string hash2)
{
    int differences = 0;
    for (int i = 0; i < hash1.Length; i++)
    {
        if (hash1[i] != hash2[i])
            differences++;
    }
    return differences == 0;
}
```

---

## Usando el Programa Interactivo

### Opción 10: Registrar Nuevo Usuario

```bash
cd D:\Desktop\ConsoleApp\SafeVault
dotnet run

# Selecciona opción: 10
```

El programa pedirá:
```
✍️ REGISTRO DE NUEVO USUARIO

Ingresa un nombre de usuario (3-20 caracteres alfanuméricos):
> john_doe

Ingresa tu email:
> john@example.com

Ingresa una contraseña (mínimo 8 caracteres, mayúscula, minúscula, número, símbolo):
> SecurePass123!

Confirma la contraseña:
> SecurePass123!

✅ ¡Usuario registrado exitosamente!
   ID: 1
   Usuario: john_doe
   Email: john@example.com

🔐 Información de seguridad:
   • Contraseña hasheada con PBKDF2 SHA256
   • Salt criptográfico generado automáticamente
   • 10,000 iteraciones para mayor seguridad
```

---

## Tabla de Usuarios en Base de Datos

Estructura SQL:

```sql
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(100) NOT NULL UNIQUE,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(MAX) NOT NULL,      -- Hash PBKDF2
    PasswordSalt NVARCHAR(MAX) NOT NULL,      -- Salt base64
    UserRole INT DEFAULT 1,                   -- 1=User, 2=Moderator, 4=Admin, 8=SuperAdmin
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETUTCDATE(),
    LastModifiedDate DATETIME DEFAULT GETUTCDATE()
);
```

---

## Ejemplo Práctico Completo

```csharp
class UsuarioRegistration
{
    private DatabaseManager dbManager;
    
    public void Registrar()
    {
        // Obtener datos del usuario
        string username = ObtenerUsername();      // john_doe
        string email = ObtenerEmail();            // john@example.com
        string password = ObtenerPassword();      // SecurePass123!
        
        // Validar
        try
        {
            InputValidator.ValidateUsername(username);
            InputValidator.ValidateEmail(email);
            InputValidator.ValidatePassword(password);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Validación fallida: {ex.Message}");
            return;
        }
        
        // Generar salt
        string salt = DatabaseManager.GenerateSalt();
        byte[] saltBytes = Convert.FromBase64String(salt);
        
        // Hashear
        string hash = DatabaseManager.HashPassword(password, saltBytes);
        
        // Guardar
        int id = dbManager.RegisterUser(username, email, hash, salt);
        
        if (id > 0)
            Console.WriteLine($"✅ Usuario {username} guardado con ID {id}");
        else
            Console.WriteLine("❌ Error al guardar");
    }
}
```

---

## Resumen de Seguridad

| Aspecto | Implementación |
|---------|----------------|
| **Validación** | Whitelist de caracteres permitidos |
| **Detección de ataques** | SQL Injection + XSS |
| **Hashing** | PBKDF2 SHA256 |
| **Salt** | 16 bytes criptográficos únicos |
| **Iteraciones** | 10,000 (NIST recomendado) |
| **Comparación** | Segura contra timing attacks |
| **Almacenamiento** | Nunca en texto plano |
| **Consultas BD** | Parametrizadas (prepared statements) |

---

**¡Ya puedes registrar y guardar usuarios de forma segura en SafeVault!** 🔐
