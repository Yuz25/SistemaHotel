$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath $PSScriptRoot
if (-not (Test-Path -LiteralPath '.venv\Scripts\python.exe')) {
    py -3 -m venv .venv
    if ($LASTEXITCODE -ne 0) { throw 'No se pudo crear el entorno. Instale Python 3.10 o posterior.' }
}
& ./.venv/Scripts/python.exe -m pip install -r requirements.txt
if ($LASTEXITCODE -ne 0) { throw 'No se instalaron las dependencias.' }
New-Item -ItemType Directory -Path instance -Force | Out-Null
if (-not (Test-Path -LiteralPath 'instance\config.json')) { Copy-Item -LiteralPath config.example.json -Destination instance/config.json }
Write-Output 'Configuración lista. Revise instance/config.json y ejecute Iniciar-Python.ps1.'
