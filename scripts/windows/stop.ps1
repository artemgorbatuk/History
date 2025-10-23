# Скрипт остановки сервисов для Windows
# Запуск: .\scripts\windows\stop.ps1

param(
    [switch]$Clean = $false
)

Write-Host "🛑 Остановка проекта History на Windows" -ForegroundColor Yellow

# Остановка сервисов
Write-Host "🛑 Остановка сервисов..." -ForegroundColor Yellow
docker-compose -f docker-compose.windows.yml down

if ($Clean) {
    Write-Host "🧹 Очистка контейнеров, образов и томов..." -ForegroundColor Yellow
    docker-compose -f docker-compose.windows.yml down --volumes --remove-orphans
    docker system prune -f
}

Write-Host "✅ Остановка завершена" -ForegroundColor Green
