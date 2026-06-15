# Script para iniciar Backend (API + MongoDB via Aspire)
# Execute com: .\start-backend.ps1

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Iniciando Backend Task Manager API   " -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$AppHostPath = "C:\Users\lxx262\source\repos\task-back\src\TaskAppNew.AppHost"

if (-Not (Test-Path $AppHostPath)) {
	Write-Host "ERRO: Diretório não encontrado: $AppHostPath" -ForegroundColor Red
	Write-Host "Ajuste a variável AppHostPath no script." -ForegroundColor Yellow
	exit 1
}

Write-Host "Navegando para: $AppHostPath" -ForegroundColor Green
Set-Location $AppHostPath

Write-Host ""
Write-Host "Iniciando Aspire AppHost..." -ForegroundColor Yellow
Write-Host "- MongoDB será iniciado em container" -ForegroundColor Gray
Write-Host "- MongoExpress estará disponível" -ForegroundColor Gray
Write-Host "- API estará em http://localhost:XXXX (veja o Dashboard)" -ForegroundColor Gray
Write-Host ""
Write-Host "Aguarde o Aspire Dashboard abrir no navegador..." -ForegroundColor Cyan
Write-Host ""

dotnet run

Write-Host ""
Write-Host "Aspire foi encerrado." -ForegroundColor Yellow
