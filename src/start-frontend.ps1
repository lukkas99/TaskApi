# Script para iniciar Frontend React
# Execute com: .\start-frontend.ps1

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Iniciando Frontend Task Manager      " -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$FrontendPath = "C:\Users\lxx262\source\repos\task-manager"

if (-Not (Test-Path $FrontendPath)) {
	Write-Host "ERRO: Diretório não encontrado: $FrontendPath" -ForegroundColor Red
	Write-Host "Ajuste a variável FrontendPath no script." -ForegroundColor Yellow
	Write-Host ""
	Write-Host "Informe o caminho correto do seu projeto React:" -ForegroundColor Cyan
	$NewPath = Read-Host "Caminho"
	if (Test-Path $NewPath) {
		$FrontendPath = $NewPath
	} else {
		Write-Host "Caminho inválido. Saindo..." -ForegroundColor Red
		exit 1
	}
}

Write-Host "Navegando para: $FrontendPath" -ForegroundColor Green
Set-Location $FrontendPath

Write-Host ""
Write-Host "Verificando node_modules..." -ForegroundColor Yellow

if (-Not (Test-Path "node_modules")) {
	Write-Host "node_modules não encontrado. Instalando dependências..." -ForegroundColor Yellow
	npm install
}

Write-Host ""
Write-Host "Iniciando Vite Dev Server..." -ForegroundColor Yellow
Write-Host "O frontend estará disponível em: http://localhost:5173" -ForegroundColor Green
Write-Host ""
Write-Host "IMPORTANTE: Certifique-se de que a API está rodando!" -ForegroundColor Cyan
Write-Host "Execute start-backend.ps1 em outro terminal se ainda não fez." -ForegroundColor Cyan
Write-Host ""

npm run dev

Write-Host ""
Write-Host "Vite Dev Server foi encerrado." -ForegroundColor Yellow
