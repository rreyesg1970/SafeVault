#!/usr/bin/env pwsh

# Script para probar la opción 10 (Registrar Nuevo Usuario)

$inputData = @"
10
testuser123
testuser@example.com
SecurePass123!
SecurePass123!
12
"@

$process = Start-Process -FilePath "dotnet" -ArgumentList "run" -NoNewWindow -RedirectStandardInput $true -RedirectStandardOutput "test_output.txt" -RedirectStandardError "test_error.txt" -WorkingDirectory "D:\Desktop\ConsoleApp\SafeVault"

# Enviar datos al proceso
$streamWriter = $process.StandardInput
foreach ($line in $inputData -split "`n") {
    if ($line.Trim()) {
        $streamWriter.WriteLine($line)
    }
}
$streamWriter.Close()

# Esperar a que termine
$process.WaitForExit()

# Mostrar salida
Write-Host "=== SALIDA ===" -ForegroundColor Green
Get-Content "test_output.txt"

Write-Host "`n=== ERRORES ===" -ForegroundColor Yellow
Get-Content "test_error.txt"
