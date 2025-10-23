# Скрипт развертывания для Windows
# Запуск: .\scripts\windows\deploy.ps1

param(
    [string]$Environment = "development",
    [switch]$Build = $false,
    [switch]$Clean = $false
)

Write-Host "🚀 Развертывание проекта History на Windows" -ForegroundColor Green

# Проверка Docker
if (-not (Get-Command docker -ErrorAction SilentlyContinue)) {
    Write-Error "❌ Docker не установлен или не найден в PATH"
    exit 1
}

# Проверка Docker Compose
if (-not (Get-Command docker-compose -ErrorAction SilentlyContinue)) {
    Write-Error "❌ Docker Compose не установлен или не найден в PATH"
    exit 1
}

# Очистка (если указан флаг)
if ($Clean) {
    Write-Host "🧹 Очистка старых контейнеров и образов..." -ForegroundColor Yellow
    docker-compose -f docker-compose.windows.yml down --volumes --remove-orphans
    docker system prune -f
}

# Сборка образов (если указан флаг)
if ($Build) {
    Write-Host "🔨 Сборка образов..." -ForegroundColor Yellow
    docker-compose -f docker-compose.windows.yml build --no-cache
}

# Запуск сервисов
Write-Host "🚀 Запуск сервисов..." -ForegroundColor Yellow
docker-compose -f docker-compose.windows.yml up -d

# Проверка статуса
Write-Host "📊 Проверка статуса сервисов..." -ForegroundColor Yellow
Start-Sleep -Seconds 10
docker-compose -f docker-compose.windows.yml ps

# Итоговый статус
Write-Host "`n📋 Результат развертывания:" -ForegroundColor Cyan
Write-Host "🌐 Frontend: http://localhost:4200" -ForegroundColor White
Write-Host "🔧 Backend API: http://localhost:5000" -ForegroundColor White
Write-Host "📚 Swagger UI: http://localhost:5000/swagger" -ForegroundColor White
Write-Host "🗄️ PostgreSQL: localhost:5433" -ForegroundColor White
Write-Host "🌐 Nginx (общий): http://localhost:8081" -ForegroundColor White

Write-Host "`n🎉 Развертывание завершено!" -ForegroundColor Green
Write-Host "Проверьте логи: docker-compose -f docker-compose.windows.yml logs" -ForegroundColor Yellow