# 🏗️ Структура проекта History

## 📁 Общая структура

```
History/
├── src/                                    # Исходный код
│   ├── Backend/                           # Backend (.NET 9.0)
│   │   ├── WebApi/                        # REST API
│   │   ├── Services/                      # Бизнес-логика
│   │   ├── Repositories/                  # Доступ к данным
│   │   └── Datasources/                   # Модели и DbContext
│   └── Frontend/                          # Frontend (Angular 20.3.6)
│       └── Client/                        # Angular приложение
├── tests/                                 # Тесты
│   ├── Unit/                             # Unit тесты
│   │   ├── Backend/                      # Backend Unit тесты
│   │   │   ├── WebApi.Tests/             # API тесты
│   │   │   ├── Services.Tests/           # Сервисы тесты
│   │   │   ├── Repositories.Tests/       # Репозитории тесты
│   │   │   └── Datasources.Tests/        # DbContext тесты
│   │   └── Frontend/                     # Frontend Unit тесты
│   │       └── Client.Tests/             # Angular тесты
│   ├── Integration/                      # Интеграционные тесты
│   │   ├── Backend/                      # Backend Integration
│   │   └── Frontend/                     # Frontend Integration
│   └── E2E/                              # End-to-End тесты
│       └── E2E.Tests/                    # Playwright E2E тесты
├── scripts/                              # Скрипты развертывания
│   ├── windows/                          # Windows PowerShell
│   └── linux/                            # Linux Bash
├── History.sln                           # Solution файл
├── docker-compose.yml                    # Production Docker Compose
├── docker-compose.windows.yml            # Development Docker Compose
├── nginx.conf                            # Production Nginx
├── nginx.local.conf                      # Development Nginx
├── DEPLOYMENT.md                         # Документация развертывания
└── README.md                             # Основная документация
```

## 🎯 Тестовые проекты

### Unit Tests
- **WebApi.Tests** - Тесты контроллеров API
- **Services.Tests** - Тесты бизнес-логики
- **Repositories.Tests** - Тесты репозиториев
- **Datasources.Tests** - Тесты моделей и DbContext
- **Client.Tests** - Angular компоненты и сервисы

### Integration Tests
- **Backend.Integration.Tests** - Полные API тесты с базой данных
- **Frontend.Integration.Tests** - Интеграционные тесты фронтенда

### E2E Tests
- **E2E.Tests** - Playwright тесты полного пользовательского сценария

## 🛠️ Технологии

### Backend
- **.NET 9.0** - Основной фреймворк
- **ASP.NET Core 9.0.10** - Web API
- **Entity Framework Core 9.0.10** - ORM
- **PostgreSQL** - База данных
- **Swagger/OpenAPI** - API документация

### Frontend
- **Angular 20.3.6** - SPA фреймворк
- **TypeScript 5.9.3** - Язык программирования
- **RxJS 7.8.2** - Реактивное программирование
- **Zone.js 0.15.1** - Change detection

### Testing
- **xUnit** - .NET тестирование
- **Moq** - Мокирование
- **FluentAssertions** - Удобные утверждения
- **Microsoft.AspNetCore.Mvc.Testing** - Интеграционные тесты
- **Microsoft.Playwright** - E2E тестирование

### DevOps
- **Docker** - Контейнеризация
- **Docker Compose** - Оркестрация
- **Nginx** - Reverse proxy
- **PowerShell/Bash** - Скрипты развертывания

## 🚀 Запуск тестов

```bash
# Все тесты
dotnet test

# Только Unit тесты
dotnet test tests/Unit/

# Только Integration тесты
dotnet test tests/Integration/

# Только E2E тесты
dotnet test tests/E2E/

# Конкретный проект
dotnet test tests/Unit/Backend/Services.Tests/
```

## 📊 Покрытие тестами

- **Unit Tests**: Изолированное тестирование каждого компонента
- **Integration Tests**: Тестирование взаимодействия между слоями
- **E2E Tests**: Тестирование полных пользовательских сценариев

## 🎨 Архитектура

Проект следует принципам **Clean Architecture**:
- **Presentation Layer** (WebApi)
- **Application Layer** (Services)
- **Infrastructure Layer** (Repositories, Datasources)
- **Domain Layer** (Models)

Тесты покрывают все слои архитектуры с соответствующими уровнями изоляции.
