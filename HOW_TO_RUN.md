# SafeVault - Cómo Ejecutar

## 🚀 Ejecutar el Programa Interactivo

```powershell
cd D:\Desktop\ConsoleApp\SafeVault
dotnet run
```

## 📋 Opciones Disponibles

El programa te muestra un menú con 7 opciones:

### 1. ✓ Validar Usuario
Prueba la validación de nombres de usuario (3-20 caracteres alfanuméricos)

**Ejemplos válidos:**
- `juan123`
- `usuario_test`
- `admin2024`

**Ejemplos inválidos:**
- `ab` (muy corto)
- `usuario!!!` (caracteres especiales)
- `este_es_un_usuario_muy_largo_para_validar` (muy largo)

---

### 2. ✓ Validar Email
Valida direcciones de email

**Ejemplos válidos:**
- `usuario@example.com`
- `juan.perez@domain.co`
- `test123@mail.org`

**Ejemplos inválidos:**
- `usuario@` (incompleto)
- `usuario @example.com` (espacio)
- `usuario@example` (sin TLD)

---

### 3. ✓ Validar Contraseña
Valida contraseñas según políticas de seguridad:
- Mínimo 8 caracteres
- Al menos 1 mayúscula
- Al menos 1 minúscula
- Al menos 1 número
- Al menos 1 carácter especial (!@#$%^&*)

**Ejemplos válidos:**
- `Secure123!`
- `MyPass@2024`
- `Pwd#Test99`

**Ejemplos inválidos:**
- `password123` (sin mayúscula ni especial)
- `Pass!1` (muy corta)
- `PASSWORD123!` (sin minúsculas)

---

### 4. 🚨 Detectar SQL Injection
Detecta intentos de inyección SQL

**Ejemplos que detectará:**
- `' OR '1'='1`
- `1 UNION SELECT NULL --`
- `'; DROP TABLE users --`
- `' AND '1'='1`
- `admin'--`
- `' OR 1=1 --`

---

### 5. 🚨 Detectar XSS
Detecta intentos de Cross-Site Scripting

**Ejemplos que detectará:**
- `<script>alert('XSS')</script>`
- `javascript:alert('XSS')`
- `<img src=x onerror=alert('XSS')>`
- `<iframe src="malicious"></iframe>`
- `<svg onload=alert('XSS')>`

---

### 6. 🧹 Sanitizar Entrada
Limpia entradas peligrosas

**Opción 1: Sanitizar para SQL**
- Escapa comillas simples
- Elimina caracteres de control

Entrada: `Test'; DROP TABLE`
Resultado: `Test''; DROP TABLE`

**Opción 2: Sanitizar para HTML**
- Codifica caracteres especiales
- Previene interpretación de HTML

Entrada: `<script>alert('XSS')</script>`
Resultado: `&lt;script&gt;alert(&#39;XSS&#39;)&lt;/script&gt;`

---

### 7. Salir
Cierra el programa

---

## 🧪 Ejecutar las Pruebas Automáticas

Si quieres ejecutar los 113 tests de seguridad:

```powershell
cd D:\Desktop\ConsoleApp\SafeVault
dotnet test
```

---

## 📦 Compilar el Proyecto

```powershell
cd D:\Desktop\ConsoleApp\SafeVault
dotnet build
```

---

## 📝 Estructura del Proyecto

```
SafeVault/
├── Program.cs                 # Programa interactivo (NUEVO)
├── Services/
│   ├── InputValidator.cs      # Validación y sanitización
│   └── DatabaseManager.cs     # Operaciones seguras de BD
├── Tests/
│   ├── TestInputValidation.cs
│   ├── TestSQLInjection.cs
│   └── TestXSSVulnerabilities.cs
├── Models/
│   └── User.cs
├── Web/
│   ├── webform.html
│   └── validation.js
├── Database/
│   └── database.sql
└── SafeVault.csproj
```

---

## 🔒 Características de Seguridad

✅ **Validación de Entrada**: Validación con whitelist  
✅ **Prevención de SQL Injection**: Consultas parametrizadas + detección  
✅ **Prevención de XSS**: Sanitización HTML + detección  
✅ **Hash Seguro**: PBKDF2 con sal criptográfica  
✅ **113 Pruebas de Seguridad**: Cobertura completa  

---

## ❓ ¿Necesitas ayuda?

Cualquier pregunta sobre las funciones de seguridad, ejecuta la opción correspondiente del menú y prueba con los ejemplos proporcionados.

¡Disfruta aprendiendo sobre seguridad! 🛡️
