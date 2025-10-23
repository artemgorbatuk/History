#!/bin/bash

# Скрипт развертывания для Linux Ubuntu
# Запуск: ./scripts/linux/deploy.sh

set -e

ENVIRONMENT=${1:-"production"}
BUILD=${2:-"false"}
CLEAN=${3:-"false"}

echo "🚀 Развертывание проекта History на Linux Ubuntu"

# Проверка Docker
if ! command -v docker &> /dev/null; then
    echo "❌ Docker не установлен"
    exit 1
fi

# Проверка Docker Compose
if ! command -v docker-compose &> /dev/null; then
    echo "❌ Docker Compose не установлен"
    exit 1
fi

# Создание необходимых директорий
echo "📁 Создание директорий..."
sudo mkdir -p /opt/history/volumes/postgres
sudo mkdir -p /opt/history/volumes/nginx
sudo mkdir -p /opt/history/volumes/certbot/conf
sudo mkdir -p /opt/history/volumes/certbot/www
sudo mkdir -p /opt/history/logs/backend
sudo mkdir -p /opt/history/logs/frontend
sudo mkdir -p /opt/history/logs/nginx
sudo mkdir -p /opt/history/app

# Установка прав доступа
sudo chown -R 1000:1000 /opt/history/volumes
sudo chown -R 1000:1000 /opt/history/logs
sudo chown -R 1000:1000 /opt/history/app

# Копирование конфигурации nginx
sudo cp nginx.conf /opt/history/app/

# Очистка (если указан флаг)
if [ "$CLEAN" = "true" ]; then
    echo "🧹 Очистка старых контейнеров и образов..."
    docker-compose down --volumes --remove-orphans
    docker system prune -f
fi

# Сборка образов (если указан флаг)
if [ "$BUILD" = "true" ]; then
    echo "🔨 Сборка образов..."
    docker-compose build --no-cache
fi

# Запуск сервисов
echo "🚀 Запуск сервисов..."
docker-compose up -d

# Проверка статуса
echo "📊 Проверка статуса сервисов..."
sleep 10
docker-compose ps

# Итоговый статус
echo ""
echo "📋 Результат развертывания:"
echo "🌐 Frontend: http://localhost:4200"
echo "🔧 Backend API: http://localhost:5000"
echo "📚 Swagger UI: http://localhost:5000/swagger"
echo "🗄️ PostgreSQL: localhost:5433"
echo "🌐 Nginx (общий): http://localhost:8081"

echo ""
echo "🎉 Развертывание завершено!"
echo "Проверьте логи: docker-compose logs"