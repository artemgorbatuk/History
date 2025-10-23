# 🚀 Руководство по развертыванию проекта History

## 📋 Обзор

Проект History поддерживает развертывание как в Windows, так и в Linux Ubuntu с использованием Docker и Docker Compose.

## 🏗️ Архитектура

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│     Nginx       │    │    Frontend     │    │    Backend      │
│   (Reverse      │◄──►│   (Angular)     │◄──►│   (.NET 9.0)    │
│    Proxy)       │    │                 │    │                 │
└─────────────────┘    └─────────────────┘    └─────────────────┘
         │                       │                       │
         └───────────────────────┼───────────────────────┘
                                 │
                    ┌─────────────────┐
                    │   PostgreSQL    │
                    │   (Database)    │
                    └─────────────────┘
```

## 🖥️ Windows развертывание

### Предварительные требования

- Windows 10/11 с WSL2
- Docker Desktop for Windows
- PowerShell 5.1 или выше

### Быстрый старт

1. **Клонирование репозитория**
   ```powershell
   git clone <repository-url>
   cd History
   ```

2. **Развертывание**
   ```powershell
   .\scripts\windows\deploy.ps1
   ```

3. **Остановка**
   ```powershell
   .\scripts\windows\stop.ps1
   ```

### Доступные URL

- **Frontend**: http://localhost:4200
- **Backend API**: http://localhost:5000
- **Swagger UI**: http://localhost:5000/swagger
- **PostgreSQL**: localhost:5433
- **Nginx (общий)**: http://localhost:8081

### Параметры скрипта

```powershell
# Развертывание с пересборкой
.\scripts\windows\deploy.ps1 -Build

# Развертывание с очисткой
.\scripts\windows\deploy.ps1 -Clean

# Остановка с очисткой
.\scripts\windows\stop.ps1 -Clean
```

## 🐧 Linux Ubuntu развертывание

### Предварительные требования

- Ubuntu 20.04 LTS или выше
- Docker 20.10+
- Docker Compose 2.0+
- sudo права

### Установка Docker

```bash
# Обновление пакетов
sudo apt update

# Установка зависимостей
sudo apt install -y apt-transport-https ca-certificates curl gnupg lsb-release

# Добавление GPG ключа Docker
curl -fsSL https://download.docker.com/linux/ubuntu/gpg | sudo gpg --dearmor -o /usr/share/keyrings/docker-archive-keyring.gpg

# Добавление репозитория Docker
echo "deb [arch=amd64 signed-by=/usr/share/keyrings/docker-archive-keyring.gpg] https://download.docker.com/linux/ubuntu $(lsb_release -cs) stable" | sudo tee /etc/apt/sources.list.d/docker.list > /dev/null

# Установка Docker
sudo apt update
sudo apt install -y docker-ce docker-ce-cli containerd.io docker-compose-plugin

# Добавление пользователя в группу docker
sudo usermod -aG docker $USER

# Перезагрузка для применения изменений
sudo reboot
```

### Быстрый старт

1. **Клонирование репозитория**
   ```bash
   git clone <repository-url>
   cd History
   ```

2. **Развертывание**
   ```bash
   ./scripts/linux/deploy.sh
   ```

3. **Остановка**
   ```bash
   ./scripts/linux/stop.sh
   ```

### Настройка SSL (для продакшена)

1. **Настройка домена**
   ```bash
   # Замените yourdomain.com на ваш домен
   ./scripts/linux/setup-ssl.sh yourdomain.com
   ```

2. **Проверка SSL**
   ```bash
   curl -I https://yourdomain.com
   ```

### Параметры скрипта

```bash
# Развертывание с пересборкой
./scripts/linux/deploy.sh production true

# Развертывание с очисткой
./scripts/linux/deploy.sh production false true

# Остановка с очисткой
./scripts/linux/stop.sh true
```

## 🔧 Конфигурация

### Переменные окружения

#### Backend (.NET 9.0)
- `ASPNETCORE_ENVIRONMENT`: Development/Production
- `ConnectionStrings__DefaultConnection`: Строка подключения к PostgreSQL

#### Frontend (Angular)
- `API_URL`: URL backend API (по умолчанию: /api)

#### PostgreSQL
- `POSTGRES_USER`: postgres
- `POSTGRES_PASSWORD`: History2024!
- `POSTGRES_DB`: History

### Порты

| Сервис | Порт | Описание |
|--------|------|----------|
| Nginx | 8081, 8443 | Веб-сервер и reverse proxy |
| Frontend | 4200 | Angular приложение |
| Backend | 5000 | .NET Web API |
| PostgreSQL | 5433 | База данных |

## 📁 Структура файлов

```
History/
├── .dockerignore                 # Исключения для Docker
├── docker-compose.windows.yml    # Конфигурация для Windows
├── docker-compose.yml            # Конфигурация для Linux
├── nginx.local.conf              # Nginx для Windows
├── nginx.conf                    # Nginx для Linux
├── scripts/
│   ├── windows/
│   │   ├── deploy.ps1            # Скрипт развертывания Windows
│   │   └── stop.ps1              # Скрипт остановки Windows
│   └── linux/
│       ├── deploy.sh             # Скрипт развертывания Linux
│       ├── stop.sh               # Скрипт остановки Linux
│       └── setup-ssl.sh          # Скрипт настройки SSL
├── src/
│   ├── Backend/
│   │   └── WebApi/
│   │       └── Dockerfile        # Dockerfile для Backend
│   └── Frontend/
│       └── Client/
│           ├── Dockerfile        # Dockerfile для Frontend
│           └── nginx.conf        # Nginx для Angular SPA
└── DEPLOYMENT.md                 # Данная документация
```

## 🐳 Docker образы

### Backend
- **Базовый образ**: mcr.microsoft.com/dotnet/aspnet:9.0
- **SDK образ**: mcr.microsoft.com/dotnet/sdk:9.0
- **Порт**: 8080 (внутренний), 5000 (внешний)

### Frontend
- **Базовый образ**: node:22-alpine (сборка), nginx:alpine (продакшен)
- **Порт**: 80 (внутренний), 4200 (внешний)

### PostgreSQL
- **Образ**: postgres:latest
- **Порт**: 5433

### Nginx
- **Образ**: nginx:alpine
- **Порты**: 8081 (HTTP), 8443 (HTTPS)

## 🔍 Мониторинг и логи

### Просмотр логов

```bash
# Все сервисы
docker-compose logs

# Конкретный сервис
docker-compose logs backend
docker-compose logs frontend
docker-compose logs postgres
docker-compose logs nginx

# Следить за логами в реальном времени
docker-compose logs -f backend
```

### Проверка статуса

```bash
# Статус контейнеров
docker-compose ps

# Использование ресурсов
docker stats

# Здоровье сервисов
docker-compose exec backend curl http://localhost:8080/health
docker-compose exec postgres pg_isready -U postgres
```

## 🛠️ Разработка

### Локальная разработка

1. **Backend**
   ```bash
   cd src/Backend/WebApi
   dotnet run
   ```

2. **Frontend**
   ```bash
   cd src/Frontend/Client
   npm install
   npm start
   ```

3. **PostgreSQL**
   ```bash
   docker run --name postgres -e POSTGRES_PASSWORD=History2024! -p 5432:5432 -d postgres:latest
   ```

### Сборка образов

```bash
# Backend
docker build -f src/Backend/WebApi/Dockerfile -t history-backend .

# Frontend
docker build -f src/Frontend/Client/Dockerfile -t history-frontend .
```

## 🔒 Безопасность

### SSL/TLS
- Автоматические SSL сертификаты через Let's Encrypt
- HSTS заголовки
- Современные TLS протоколы (1.2, 1.3)

### Заголовки безопасности
- X-Frame-Options: DENY
- X-Content-Type-Options: nosniff
- X-XSS-Protection: 1; mode=block
- Content-Security-Policy
- Referrer-Policy

### Rate Limiting
- Ограничение запросов к API: 10 запросов/секунду
- Защита от DDoS атак

## 🚨 Устранение неполадок

### Частые проблемы

1. **Порт уже используется**
   ```bash
   # Найти процесс, использующий порт
   sudo netstat -tulpn | grep :80
   
   # Остановить процесс
   sudo kill -9 <PID>
   ```

2. **Ошибки прав доступа**
   ```bash
   # Исправить права на директории
   sudo chown -R 1000:1000 /opt/history/
   ```

3. **Контейнеры не запускаются**
   ```bash
   # Проверить логи
   docker-compose logs
   
   # Перезапустить
   docker-compose restart
   ```

4. **SSL сертификаты не работают**
   ```bash
   # Проверить домен
   nslookup yourdomain.com
   
   # Пересоздать сертификаты
   ./scripts/linux/setup-ssl.sh yourdomain.com
   ```

### Полезные команды

```bash
# Очистка Docker
docker system prune -a

# Пересборка без кэша
docker-compose build --no-cache

# Просмотр использования диска
docker system df

# Очистка томов
docker volume prune
```

## 📞 Поддержка

При возникновении проблем:

1. Проверьте логи: `docker-compose logs`
2. Убедитесь, что все порты свободны
3. Проверьте права доступа к директориям
4. Обратитесь к документации Docker и Docker Compose

## 📚 Дополнительные ресурсы

- [Docker Documentation](https://docs.docker.com/)
- [Docker Compose Documentation](https://docs.docker.com/compose/)
- [.NET Docker Images](https://hub.docker.com/_/microsoft-dotnet)
- [Angular Documentation](https://angular.io/docs)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)
- [Nginx Documentation](https://nginx.org/en/docs/)
