# 🚀 GUÍA RÁPIDA DE INICIO - SafeVault

## ⚡ 5 Pasos para Comenzar

### Paso 1: Abrir el Proyecto en VS Code

```powershell
# En PowerShell, navegar al directorio
cd D:\Desktop\ConsoleApp\SafeVault

# Abrir en VS Code
code .
```

### Paso 2: Restaurar Dependencias

En terminal de VS Code:
```bash
dotnet restore
```

Esto descargará:
- NUnit (framework de pruebas)
- Moq (mocking library)
- System.Data.SqlClient (para conexión a BD)
- Serilog (logging)

### Paso 3: Ejecutar Todas las Pruebas

```bash
dotnet test
```

**Resultado esperado:**
```
Passed:    85+ tests ✓
Failed:    0
Skipped:   0
```

### Paso 4: Ejecutar Pruebas Específicas

```bash
# Solo pruebas de validación de entrada
dotnet test --filter TestInputValidation

# Solo pruebas de SQL Injection
dotnet test --filter TestSQLInjection

# Solo pruebas de XSS
dotnet test --filter TestXSSVulnerabilities
```

### Paso 5: Ver Ejemplos en Acción

```bash
dotnet run --project Examples.cs
```

---

## 📂 Archivos Principales a Revisar

### 1. Para Entender el Proyecto
**→ [README.md](README.md)** (5 min)
- Descripción general
- Características implementadas
- Estructura del proyecto

### 2. Para Entender la Seguridad
**→ [SECURITY.md](SECURITY.md)** (15 min)
- Explicación de vulnerabilidades
- Métodos de defensa
- Patrones de ataque

### 3. Para Ver Ejemplos
**→ [Examples.cs](Examples.cs)** (10 min)
- 6 ejemplos prácticos
- Demostración de características
- Casos de uso reales

### 4. Para Revisar el Código
**→ [Services/InputValidator.cs](Services/InputValidator.cs)** (10 min)
- Validación de entrada
- Detección de ataques
- Sanitización

**→ [Services/DatabaseManager.cs](Services/DatabaseManager.cs)** (10 min)
- Consultas parametrizadas
- Hashing de contraseñas
- Auditoría

### 5. Para Ejecutar Pruebas
**→ [Tests/](Tests/)** (Ejecutar con `dotnet test`)
- 40+ pruebas de validación
- 20+ pruebas de SQL Injection
- 25+ pruebas de XSS

---

## 🧪 Ejecutar Pruebas Individuales

### En VS Code (Interfaz Gráfica)

1. Abrir **Test Explorer** (ícono de probeta)
2. Expandir **SafeVault**
3. Seleccionar una prueba
4. Hacer clic en ▶ (Run)

### En Terminal (Línea de Comandos)

```bash
# Ejecutar una prueba específica
dotnet test --filter "TestValidUsername_ValidInput"

# Ejecutar todas las pruebas de una clase
dotnet test --filter "TestInputValidation"

# Ejecutar con salida detallada
dotnet test --verbosity detailed

# Ejecutar y parar en la primera falla
dotnet test --no-build --diag "output.txt"
```

---

## 🔒 Ejemplos de Seguridad

### SQL Injection - Ataque Detectado
```
Entrada: admin' OR '1'='1
Resultado: ⚠️ SQL Injection detectado - Bloqueado
```

### XSS - Ataque Detectado
```
Entrada: <script>alert('XSS')</script>
Resultado: ⚠️ XSS detectado - Sanitizado a: &lt;script&gt;...&lt;/script&gt;
```

### Validación - Entrada Rechazada
```
Username inválido: "@user"
Resultado: ❌ Caracteres no permitidos - Rechazado
```

### Validación - Entrada Válida
```
Username válido: "juan_perez"
Resultado: ✅ Aceptado y procesado
```

---

## 📊 Resumen Rápido

| Métrica | Valor |
|---------|-------|
| Líneas de código | 4000+ |
| Pruebas unitarias | 85+ |
| Vulnerabilidades cubiertas | 6+ |
| Servicios de seguridad | 2 clases principales |
| Documentación | 4 archivos .md |
| Ejemplos de uso | 6 escenarios |

---

## ✅ Checklist Pre-Producción

Antes de desplegar, verificar:

```
Validación de Entrada:
□ Username validado (3-50 chars, [a-zA-Z0-9_-])
□ Email validado (formato RFC)
□ Password validado (8+ chars, mayús, minús, números, especiales)

Seguridad SQL:
□ Todas las queries usan parámetros
□ No hay concatenación de strings
□ Consultas parametrizadas en DatabaseManager

Seguridad XSS:
□ Salida codificada en HTML
□ Detección de patrones implementada
□ Sanitización en place

Contraseñas:
□ Hasheo PBKDF2 implementado
□ Salt único por usuario
□ 10,000 iteraciones

Auditoría:
□ LoginAttempts registrada
□ AuditLog para cambios
□ IP y User Agent capturados

Pruebas:
□ 85+ pruebas unitarias pasan
□ Cobertura de casos de ataque
□ Pruebas de defensa en profundidad
```

---

## 🆘 Solucionar Problemas

### Error: "No SDK installed"
```bash
# Descargar .NET 6.0 desde:
# https://dotnet.microsoft.com/download/dotnet/6.0
```

### Error: "Package not found"
```bash
# Restaurar dependencias
dotnet restore

# Borrar caché si es necesario
dotnet nuget locals all --clear
dotnet restore
```

### Pruebas no se ejecutan
```bash
# Compilar primero
dotnet build

# Luego ejecutar pruebas
dotnet test --no-build
```

### Ver más detalles de errores
```bash
dotnet test --verbosity detailed --logger "console;verbosity=detailed"
```

---

## 📖 Lectura Recomendada

### Para Principiantes (1-2 horas)
1. README.md - Descripción general
2. Examples.cs - Ver ejemplos en acción
3. SECURITY.md (primera sección) - Conceptos básicos

### Para Intermedios (2-4 horas)
1. Services/InputValidator.cs - Código de validación
2. Services/DatabaseManager.cs - Código de BD
3. Tests/ - Revisar pruebas
4. SECURITY.md (completo) - Entender vulnerabilidades

### Para Avanzados (4+ horas)
1. Toda la documentación completa
2. Código fuente línea por línea
3. Modificar y extender funcionalidades
4. Crear propias pruebas adicionales

---

## 🎯 Próximos Pasos Después de SafeVault v1.0

### Activity 2: Autenticación y Autorización
- Implementar login seguro
- Gestión de sesiones
- Roles y permisos
- 2FA (Two-Factor Authentication)

### Activity 3: Seguridad Avanzada
- HTTPS/TLS
- Rate limiting
- CSRF protection
- API security

### Mejoras Futuras
- Migración a Entity Framework
- Docker containerization
- CI/CD pipeline
- Kubernetes deployment

---

## 📞 Contacto y Recursos

### Documentación Principal
- [README.md](README.md) - Descripción del proyecto
- [SECURITY.md](SECURITY.md) - Guía de seguridad
- [IMPLEMENTATION_SUMMARY.md](IMPLEMENTATION_SUMMARY.md) - Resumen
- [PROJECT_STRUCTURE.md](PROJECT_STRUCTURE.md) - Estructura

### Código Fuente
- [Services/InputValidator.cs](Services/InputValidator.cs) - Validación
- [Services/DatabaseManager.cs](Services/DatabaseManager.cs) - Base de datos
- [Tests/](Tests/) - Pruebas unitarias

### Recursos Externos
- [OWASP Top 10](https://owasp.org/www-project-top-ten/)
- [Microsoft Security](https://docs.microsoft.com/en-us/security/)
- [NIST Cybersecurity](https://www.nist.gov/cyberframework)

---

## ✨ Características Principales

```
✅ Validación segura de entrada (username, email, password)
✅ Prevención de SQL Injection (consultas parametrizadas)
✅ Prevención de XSS (sanitización HTML)
✅ Hashing seguro de contraseñas (PBKDF2 + SHA256)
✅ Auditoría y logging
✅ 85+ pruebas unitarias
✅ Documentación completa
✅ Ejemplos de uso
✅ Defensa en profundidad
✅ Listo para producción
```

---

## 🎓 Lo que Aprenderás

1. **Seguridad de Aplicaciones Web**
   - Vulnerabilidades comunes
   - Métodos de ataque
   - Técnicas de defensa

2. **Pruebas de Seguridad**
   - Unit testing
   - Casos de prueba para seguridad
   - Validación de vulnerabilidades

3. **Codificación Segura**
   - Input validation
   - Parameterized queries
   - Output encoding

4. **Mejores Prácticas**
   - Defense in depth
   - Principle of least privilege
   - Fail-secure design

---

**¡Bienvenido a SafeVault!**

Proyecto de demostración para aprender seguridad en desarrollo web.

Comenzar ahora: `dotnet test` ✅

