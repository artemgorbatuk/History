#!/bin/bash

# Скрипт настройки SSL сертификатов для Linux Ubuntu
# Запуск: ./scripts/linux/setup-ssl.sh yourdomain.com

set -e

DOMAIN=${1:-"history.yourdomain.com"}

if [ "$DOMAIN" = "history.yourdomain.com" ]; then
    echo "❌ Укажите домен: ./scripts/linux/setup-ssl.sh yourdomain.com"
    exit 1
fi

echo "🔐 Настройка SSL сертификатов для домена: $DOMAIN"

# Проверка Docker
if ! command -v docker &> /dev/null; then
    echo "❌ Docker не установлен"
    exit 1
fi

# Создание необходимых директорий
echo "📁 Создание директорий для SSL..."
sudo mkdir -p /opt/history/volumes/certbot/conf
sudo mkdir -p /opt/history/volumes/certbot/www
sudo chown -R 1000:1000 /opt/history/volumes/certbot

# Обновление nginx.conf с правильным доменом
echo "📝 Обновление конфигурации nginx..."
sed -i "s/history.yourdomain.com/$DOMAIN/g" nginx.conf
sudo cp nginx.conf /opt/history/app/

# Запуск временного nginx для получения сертификатов
echo "🚀 Запуск временного nginx..."
docker-compose up -d nginx

# Ожидание запуска nginx
echo "⏳ Ожидание запуска nginx..."
sleep 10

# Получение SSL сертификатов
echo "🔐 Получение SSL сертификатов..."
docker run --rm \
    -v /opt/history/volumes/certbot/conf:/etc/letsencrypt \
    -v /opt/history/volumes/certbot/www:/var/www/certbot \
    certbot/certbot certonly \
    --webroot \
    --webroot-path=/var/www/certbot \
    --email admin@$DOMAIN \
    --agree-tos \
    --no-eff-email \
    -d $DOMAIN \
    -d www.$DOMAIN

# Перезапуск nginx с SSL
echo "🔄 Перезапуск nginx с SSL..."
docker-compose restart nginx

# Проверка SSL
echo "🔍 Проверка SSL сертификатов..."
sleep 5

if curl -f https://$DOMAIN > /dev/null 2>&1; then
    echo "✅ SSL сертификаты настроены успешно!"
    echo "🌐 Сайт доступен по адресу: https://$DOMAIN"
else
    echo "❌ Ошибка настройки SSL сертификатов"
    echo "Проверьте логи: docker-compose logs nginx"
fi

# Настройка автоматического обновления сертификатов
echo "⏰ Настройка автоматического обновления сертификатов..."
(crontab -l 2>/dev/null; echo "0 12 * * * docker run --rm -v /opt/history/volumes/certbot/conf:/etc/letsencrypt -v /opt/history/volumes/certbot/www:/var/www/certbot certbot/certbot renew --quiet && docker-compose restart nginx") | crontab -

echo "✅ Настройка SSL завершена!"
