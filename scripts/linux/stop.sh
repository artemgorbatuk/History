#!/bin/bash

# Скрипт остановки сервисов для Linux Ubuntu
# Запуск: ./scripts/linux/stop.sh

set -e

CLEAN=${1:-"false"}

echo "🛑 Остановка проекта History на Linux Ubuntu"

# Остановка сервисов
echo "🛑 Остановка сервисов..."
docker-compose down

if [ "$CLEAN" = "true" ]; then
    echo "🧹 Очистка контейнеров, образов и томов..."
    docker-compose down --volumes --remove-orphans
    docker system prune -f
fi

echo "✅ Остановка завершена"
