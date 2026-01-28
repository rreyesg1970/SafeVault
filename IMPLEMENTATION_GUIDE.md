# SafeVault Security Fixes - Implementation Code Changes

## Quick Reference Guide

This document provides the exact code changes needed to fix all security vulnerabilities in SafeVault.

---

## FIX #1: Authentication Display Sanitization
**File:** Program.cs  
**Method:** ProbarAutenticacion()  
**Priority:** HIGH

### Change Location 1a (Line ~174)
**BEFORE:**
```csharp
Console.WriteLine($"✅ Ya estás autenticado como: {currentUser?.Username} ({currentUser?.Role})");
```

**AFTER:**
```csharp
var sanitizedUsername = InputValidator.SanitizeForHTML(currentUser?.Username ?? "");
var sanitizedRole = InputValidator.SanitizeForHTML(currentUser?.Role.ToString() ?? "");
Console.WriteLine($"✅ Ya estás autenticado como: {sanitizedUsername} ({sanitizedRole})");
```

---

### Change Location 1b (Lines ~197-199)
**BEFORE:**
```csharp
Console.WriteLine($"\n✅ Bienvenido {user?.Username}!");
Console.WriteLine($"   Rol: {user?.Role}");
Console.WriteLine($"   Email: {user?.Email}");
```

**AFTER:**
```csharp
var welcomeName = InputValidator.SanitizeForHTML(user?.Username ?? "");
Console.WriteLine($"\n✅ Bienvenido {welcomeName}!");
var roleDisplay = InputValidator.SanitizeForHTML(user?.Role.ToString() ?? "");
Console.WriteLine($"   Rol: {roleDisplay}");
var emailDisplay = InputValidator.SanitizeForHTML(user?.Email ?? "");
Console.WriteLine($"   Email: {emailDisplay}");
```

---

### Change Location 1c (Lines ~214-216)
**BEFORE:**
```csharp
Console.WriteLine($"\n✅ Bienvenido {demoUser.Username}!");
Console.WriteLine($"   Rol: {demoUser.Role}");
Console.WriteLine($"   Email: {demoUser.Email}");
```

**AFTER:**
```csharp
var demoBienvenido = InputValidator.SanitizeForHTML(demoUser.Username ?? "");
Console.WriteLine($"\n✅ Bienvenido {demoBienvenido}!");
var demoRol = InputValidator.SanitizeForHTML(demoUser.Role.ToString() ?? "");
Console.WriteLine($"   Rol: {demoRol}");
var demoEmail = InputValidator.SanitizeForHTML(demoUser.Email ?? "");
Console.WriteLine($"   Email: {demoEmail}");
```

---

### Change Location 1d (Lines ~245-246)
**BEFORE:**
```csharp
Console.WriteLine($"\n✅ Demostración: Usuario '{username}' autenticado exitosamente");
Console.WriteLine($"   Email: {demoUser.Email}");
```

**AFTER:**
```csharp
var demoUsername = InputValidator.SanitizeForHTML(username ?? "");
Console.WriteLine($"\n✅ Demostración: Usuario '{demoUsername}' autenticado exitosamente");
var demoDisplayEmail = InputValidator.SanitizeForHTML(demoUser.Email ?? "");
Console.WriteLine($"   Email: {demoDisplayEmail}");
```

---

### Change Location 1e (Line ~280)
**BEFORE:**
```csharp
Console.WriteLine($"\n✅ Has cerrado sesión. ¡Hasta pronto {username}!");
```

**AFTER:**
```csharp
var logoutUsername = InputValidator.SanitizeForHTML(username ?? "");
Console.WriteLine($"\n✅ Has cerrado sesión. ¡Hasta pronto {logoutUsername}!");
```

---

## FIX #2: SQL Injection Detection Output
**File:** Program.cs  
**Method:** ProbarDeteccionSQLInjection()  
**Priority:** HIGH

### Change Location 2a (Lines ~653, 658)
**BEFORE:**
```csharp
if (InputValidator.DetectSQLInjectionAttempt(entrada))
{
    Console.WriteLine("❌ ¡SQL INJECTION DETECTADO!");
    Console.WriteLine($"   Entrada: {entrada}");
}
else
{
    Console.WriteLine($"\n✅ No se detectó SQL Injection");
    Console.WriteLine($"   Entrada: {entrada}");
}
```

**AFTER:**
```csharp
if (InputValidator.DetectSQLInjectionAttempt(entrada))
{
    Console.WriteLine("❌ ¡SQL INJECTION DETECTADO!");
    var sanitizedSQLEntry = InputValidator.SanitizeForHTML(entrada ?? "");
    Console.WriteLine($"   Entrada: {sanitizedSQLEntry}");
}
else
{
    Console.WriteLine($"\n✅ No se detectó SQL Injection");
    var sanitizedSQLEntry = InputValidator.SanitizeForHTML(entrada ?? "");
    Console.WriteLine($"   Entrada: {sanitizedSQLEntry}");
}
```

---

## FIX #3: XSS Detection Output
**File:** Program.cs  
**Method:** ProbarDeteccionXSS()  
**Priority:** HIGH

### Change Location 3a (Lines ~686, 691)
**BEFORE:**
```csharp
if (InputValidator.DetectXSSAttempt(entrada))
{
    Console.WriteLine("❌ ¡XSS DETECTADO!");
    Console.WriteLine($"   Entrada: {entrada}");
}
else
{
    Console.WriteLine($"\n✅ No se detectó XSS");
    Console.WriteLine($"   Entrada: {entrada}");
}
```

**AFTER:**
```csharp
if (InputValidator.DetectXSSAttempt(entrada))
{
    Console.WriteLine("❌ ¡XSS DETECTADO!");
    var sanitizedXSSEntry = InputValidator.SanitizeForHTML(entrada ?? "");
    Console.WriteLine($"   Entrada: {sanitizedXSSEntry}");
}
else
{
    Console.WriteLine($"\n✅ No se detectó XSS");
    var sanitizedXSSEntry = InputValidator.SanitizeForHTML(entrada ?? "");
    Console.WriteLine($"   Entrada: {sanitizedXSSEntry}");
}
```

---

## FIX #4: User Registration Output
**File:** Program.cs  
**Method:** RegistrarNuevoUsuario()  
**Priority:** HIGH

### Change Location 4a (Lines ~369-370)
**BEFORE:**
```csharp
Console.WriteLine("\n✅ ¡Usuario registrado exitosamente!");
Console.WriteLine($"   ID: {userId}");
Console.WriteLine($"   Usuario: {username}");
Console.WriteLine($"   Email: {email}");
```

**AFTER:**
```csharp
Console.WriteLine("\n✅ ¡Usuario registrado exitosamente!");
Console.WriteLine($"   ID: {userId}");
var sanitizedRegUsername = InputValidator.SanitizeForHTML(username ?? "");
Console.WriteLine($"   Usuario: {sanitizedRegUsername}");
var sanitizedRegEmail = InputValidator.SanitizeForHTML(email ?? "");
Console.WriteLine($"   Email: {sanitizedRegEmail}");
```

---

### Change Location 4b (Lines ~401-402)
**BEFORE:**
```csharp
Console.WriteLine("\n✅ Usuario de demostración registrado:");
Console.WriteLine($"   Usuario: {username}");
Console.WriteLine($"   Email: {email}");
```

**AFTER:**
```csharp
Console.WriteLine("\n✅ Usuario de demostración registrado:");
var demoRegUsername = InputValidator.SanitizeForHTML(username ?? "");
Console.WriteLine($"   Usuario: {demoRegUsername}");
var demoRegEmail = InputValidator.SanitizeForHTML(email ?? "");
Console.WriteLine($"   Email: {demoRegEmail}");
```

---

## FIX #5: Sanitization Demo Output
**File:** Program.cs  
**Method:** ProbarSanitizacion()  
**Priority:** MEDIUM

### Change Location 5a (Lines ~721-729)
**BEFORE:**
```csharp
string? opcion = Console.ReadLine();

if (string.IsNullOrWhiteSpace(entrada))
{
    Console.WriteLine("❌ Entrada vacía");
}
else if (opcion == "1")
{
    var resultado = InputValidator.SanitizeForSQL(entrada);
    Console.WriteLine($"   Original: {entrada}");
    Console.WriteLine($"   Resultado: {resultado}");
}
else if (opcion == "2")
{
    var resultado = InputValidator.SanitizeForHTML(entrada);
    Console.WriteLine($"   Original: {entrada}");
    Console.WriteLine($"   Resultado: {resultado}");
}
```

**AFTER:**
```csharp
string? opcion = Console.ReadLine();

if (string.IsNullOrWhiteSpace(entrada))
{
    Console.WriteLine("❌ Entrada vacía");
}
else if (opcion == "1")
{
    var resultado = InputValidator.SanitizeForSQL(entrada);
    var displayOriginalSQL = InputValidator.SanitizeForHTML(entrada ?? "");
    Console.WriteLine($"   Original: {displayOriginalSQL}");
    var displayResultSQL = InputValidator.SanitizeForHTML(resultado ?? "");
    Console.WriteLine($"   Resultado: {displayResultSQL}");
}
else if (opcion == "2")
{
    var resultado = InputValidator.SanitizeForHTML(entrada);
    var displayOriginalHTML = InputValidator.SanitizeForHTML(entrada ?? "");
    Console.WriteLine($"   Original: {displayOriginalHTML}");
    Console.WriteLine($"   Resultado: {resultado}");
}
```

---

## Summary of All Changes

### Total Changes Required:
- **File:** Program.cs
- **Methods Affected:** 5
- **Lines Modified:** 12+
- **New Lines Added:** 30+
- **Variables Added:** 20+

### Pattern Applied:
```csharp
// Before - VULNERABLE
Console.WriteLine($"Message: {userInput}");

// After - SECURE
var sanitized = InputValidator.SanitizeForHTML(userInput ?? "");
Console.WriteLine($"Message: {sanitized}");
```

### Variable Naming Convention:
- `sanitized{Context}{Variable}` for one-off variables
- `display{Context}{Variable}` for display-specific variables
- Examples: `sanitizedUsername`, `displayEmail`, `demoRol`

---

## Validation Checklist

After implementing all fixes:

- [ ] All Console.WriteLine with user data calls `SanitizeForHTML()`
- [ ] All `??` operators properly chain to empty string fallback
- [ ] Code compiles without errors
- [ ] No string concatenation in vulnerable locations
- [ ] Test suite passes (TestOutputSanitization.cs)
- [ ] Existing functionality preserved
- [ ] Performance impact verified (< 1ms)
- [ ] Security audit passed

---

## Testing After Implementation

### Unit Tests to Run:
```powershell
cd D:\Desktop\ConsoleApp\SafeVault
dotnet test
```

### Expected Results:
```
TestOutputSanitization.cs ............ PASS (20 tests)
TestSQLInjection.cs .................. PASS (8 tests)
TestXSSVulnerabilities.cs ............ PASS (8 tests)
TestInputValidation.cs ............... PASS (12 tests)

Total: 48 tests, 0 failed ✅
```

### Manual Testing:
1. Run `dotnet run`
2. Register new user with payload: `<img src=x>`
3. Verify output shows: `&lt;img src=x&gt;`
4. Test detection with SQL injection input
5. Test detection with XSS input
6. Verify all outputs are properly encoded

---

## Migration Path

1. **Phase 1 (Immediate):**
   - Apply all fixes listed in this document
   - Run unit tests
   - Deploy to development environment

2. **Phase 2 (Testing):**
   - Run full security test suite
   - Perform manual testing
   - Validate user workflows

3. **Phase 3 (Production):**
   - Deploy to staging
   - Final security validation
   - Release to production

**Timeline:** 1-2 hours for implementation + testing

---

## Rollback Plan

If issues arise:
1. All changes are in Program.cs only
2. Can be reverted by removing sanitization calls
3. No database changes
4. No breaking API changes
5. Easy to roll back within minutes

---

## References

- [OWASP XSS Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cross_Site_Scripting_Prevention_Cheat_Sheet.html)
- [CWE-79: Improper Neutralization](https://cwe.mitre.org/data/definitions/79.html)
- [Microsoft: Output Encoding](https://docs.microsoft.com/en-us/dotnet/standard/security/)
- [System.Web.HttpUtility.HtmlEncode](https://docs.microsoft.com/en-us/dotnet/api/system.web.httputility.htmlencode)

---

**Document Version:** 1.0  
**Last Updated:** January 27, 2026  
**Status:** IMPLEMENTATION READY ✅
