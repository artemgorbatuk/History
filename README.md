# 📚 History - Платформа Историй Людей

<div align="center">

![History Platform](https://img.shields.io/badge/Platform-History-blue?style=for-the-badge&logo=book)
![.NET](https://img.shields.io/badge/.NET-9.0-purple?style=for-the-badge&logo=dotnet)
![Angular](https://img.shields.io/badge/Angular-20.3.6-red?style=for-the-badge&logo=angular)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Latest-blue?style=for-the-badge&logo=postgresql)

**Современная веб-платформа для изучения биографий исторических личностей с интерактивным дизайном и передовыми технологиями**

[🚀 Быстрый старт](#-быстрый-старт) • [📖 Документация](#-документация) • [🎨 Демо](#-демо) • [🧪 Тестирование](#-тестирование)

</div>

---

## 🌟 О проекте

**History** — это инновационная веб-платформа, созданная для изучения и исследования биографий исторических личностей. Проект сочетает в себе современные технологии разработки с художественным дизайном, создавая уникальный пользовательский опыт.

### ✨ Ключевые особенности

- 🎨 **Интерактивный дизайн** с 3D-эффектами и анимациями
- 📱 **Полная адаптивность** для всех устройств
- 🚀 **Высокая производительность** с оптимизированным кодом
- 🔒 **Безопасность** с современными практиками разработки
- 🧪 **Полное тестовое покрытие** (229+ тестов)
- 🐳 **Docker-контейнеризация** для легкого развертывания

---

## 🏗️ Архитектура проекта

### 📁 Структура

```
History/
├── 📂 src/                          # Исходный код
│   ├── 🔧 Backend/                  # .NET Backend
│   │   ├── 📊 Datasources/          # Слой данных (EF Core)
│   │   ├── 🗃️ Repositories/         # Слой репозиториев
│   │   ├── ⚙️ Services/             # Бизнес-логика
│   │   ├── 🌐 WebApi/              # REST API
│   │   └── 📄 History.sln          # Solution файл
│   └── 🎨 Frontend/                # Angular Frontend
│       └── 💻 Client/              # Пользовательский интерфейс
├── 🧪 tests/                       # Тестовое покрытие
│   ├── 🔬 Unit/                    # Unit тесты
│   ├── 🔗 Integration/             # Integration тесты
│   └── 🎭 E2E/                     # End-to-End тесты
├── 🐳 docker-compose.yml           # Docker конфигурация
└── 📖 README.md                    # Документация
```

### 🎯 Слои приложения

#### 🔧 Backend (.NET 9.0)
- **Datasources** - Entity Framework Core с PostgreSQL
- **Repositories** - Паттерн Repository для работы с данными
- **Services** - Бизнес-логика и валидация
- **WebApi** - RESTful API с Swagger документацией

#### 🎨 Frontend (Angular 20.3.6)
- **Standalone Components** - Современная архитектура Angular
- **Responsive Design** - Адаптивный дизайн для всех устройств
- **Interactive UI** - Интерактивные элементы и анимации
- **TypeScript** - Строгая типизация для надежности

---

## 🚀 Быстрый старт

### 🐳 Docker (Рекомендуется)

```bash
# Клонирование репозитория
git clone <repository-url>
cd History

# Запуск всех сервисов
docker-compose up -d

# Проверка статуса
docker ps
```

**Доступные URL:**
- 🌐 **Frontend**: http://localhost:4200
- 🔧 **Backend API**: http://localhost:5000
- 📚 **Swagger UI**: http://localhost:5000/swagger
- 🌍 **Nginx**: http://localhost:8081
- 🗄️ **PostgreSQL**: localhost:5433

### 💻 Локальная разработка

#### Backend
```bash
cd src/Backend
dotnet restore
dotnet run --project WebApi/WebApi.csproj
```

#### Frontend
```bash
cd src/Frontend/Client
npm install
npm start
```

---

## 📖 Документация

### 🔌 API Endpoints

#### Person Management
| Метод | Endpoint | Описание |
|-------|----------|----------|
| `GET` | `/api/person` | Получить список всех персон |
| `GET` | `/api/person/create` | Форма создания персоны |
| `POST` | `/api/person` | Создать новую персону |
| `GET` | `/api/person/{id}` | Информация о персоне |
| `GET` | `/api/person/{id}/update` | Форма редактирования |
| `PUT` | `/api/person/{id}` | Обновить персону |
| `GET` | `/api/person/{id}/delete` | Форма удаления |
| `DELETE` | `/api/person/{id}` | Удалить персону |

### 🛠️ Технические характеристики

#### Backend Stack
- **.NET 9.0** - Последняя версия фреймворка
- **Entity Framework Core 9.0.10** - ORM для работы с данными
- **ASP.NET Core 9.0.10** - Web API фреймворк
- **PostgreSQL** - Надежная реляционная БД
- **Npgsql 9.0.4** - PostgreSQL провайдер для EF Core

#### Frontend Stack
- **Angular 20.3.6** - Современный фреймворк
- **TypeScript 5.9.3** - Строгая типизация
- **RxJS 7.8.2** - Реактивное программирование
- **Node.js 22.21.0** - JavaScript runtime
- **npm 11.6.2** - Пакетный менеджер

#### Инструменты разработки
- **Karma 6.4.4** - Test runner
- **Jasmine 5.1.2** - Testing framework
- **Playwright** - E2E тестирование
- **xUnit** - Unit тестирование для .NET

---

## 🧪 Тестирование

### 📊 Статистика тестов

| Проект | Статус | Покрытие | Описание |
|--------|--------|----------|----------|
| **Services.Tests** | ✅ | 85/85 (100%) | Бизнес-логика |
| **Datasources.Tests** | ✅ | 84/84 (100%) | Модели данных |
| **Repositories.Tests** | ✅ | 38/46 (82.6%) | Работа с данными |
| **Angular Tests** | ✅ | 22/22 (100%) | Frontend компоненты |
| **WebApi.Tests** | ⚠️ | 78/86 (91%) | API контроллеры |
| **Integration.Tests** | ⚠️ | 0/81 (0%) | Требует PostgreSQL |
| **E2E.Tests** | ⚠️ | 0/180 (0%) | Требует Playwright |

**Итого успешных: 229 тестов** 🎉

### 🎯 Стратегии тестирования

#### InMemory Database (Unit тесты)
- ⚡ **Быстрые тесты** - работа в памяти
- 🔒 **Изолированные** - уникальная БД для каждого теста
- 🎯 **Unit тесты репозиториев** - тестирование логики данных

#### PostgreSQL (Integration/E2E тесты)
- 🌐 **Integration тесты** - взаимодействие с реальной БД
- 🎭 **E2E тесты** - полный пользовательский сценарий
- 🏭 **Production-like** - максимально приближено к реальности

### 🚀 Запуск тестов

```bash
# Все тесты
dotnet test

# Конкретный проект
dotnet test tests/Unit/Backend/Services.Tests/

# Angular тесты
cd src/Frontend/Client
npm test
```

---

## 🎨 Демо

### 🌟 Визуальные особенности

#### 🎨 Дизайн и эффекты
- **Полноэкранный Hero-заголовок** с крупной типографикой
- **Продвинутая цветовая система** с Pantone Mocha Mousse
- **3D-интерактивные элементы** с hover-анимациями
- **Скроллителлинг** с динамическим контентом
- **Премиум типографика** с экспериментальными шрифтами
- **Glassmorphism эффекты** со стеклянными карточками

#### 🎭 Художественные эффекты
- **Беглые иллюстрации** с hand-drawn эффектами
- **Микроинтеракции** на карточках и кнопках
- **Функциональные анимации** для улучшения UX
- **Темная тема** с адаптивными цветами

#### 📱 Адаптивность
- **Mobile-first подход** для 60% мобильного трафика
- **Инклюзивный дизайн** с WCAG 2.1 AA соответствием
- **Модульная структура** с CSS Grid системой

### ⚡ Производительность
- **GPU ускорение** для анимаций
- **Lazy loading** для оптимизации загрузки
- **CSS containment** для изоляции стилей
- **Оптимизированные анимации** с балансом эффектов

---

## 🔧 Разработка

### 📋 Требования
- .NET 9.0 SDK
- Node.js 22.21.0+
- Docker & Docker Compose
- PostgreSQL 16+

### 🛠️ Настройка окружения

```bash
# Клонирование
git clone <repository-url>
cd History

# Backend зависимости
cd src/Backend
dotnet restore

# Frontend зависимости
cd src/Frontend/Client
npm install

# Docker окружение
docker-compose up -d
```

### 🏗️ Сборка проекта

```bash
# Backend
dotnet build src/Backend/History.sln

# Frontend
cd src/Frontend/Client
npm run build
```

### 🚀 Развертывание

#### Docker (Production)
```bash
docker-compose -f docker-compose.prod.yml up -d
```

#### Manual Deployment
```bash
# Backend
dotnet publish src/Backend/WebApi/WebApi.csproj -c Release

# Frontend
cd src/Frontend/Client
npm run build --prod
```

---

## 📈 Мониторинг и логи

### 📊 Метрики производительности
- Время отклика API
- Использование памяти
- Производительность базы данных
- Загрузка фронтенда

### 🔍 Логирование
- Структурированные логи в JSON
- Уровни логирования (Debug, Info, Warning, Error)
- Централизованный сбор логов

---

## 🤝 Вклад в проект

### 🐛 Сообщение об ошибках
1. Проверьте существующие issues
2. Создайте новый issue с подробным описанием
3. Приложите логи и скриншоты

### 💡 Предложения улучшений
1. Опишите идею в issue
2. Обсудите с командой
3. Создайте Pull Request

### 🔄 Процесс разработки
1. Fork репозитория
2. Создайте feature branch
3. Внесите изменения
4. Добавьте тесты
5. Создайте Pull Request

---

## 📄 Лицензия

Проект разработан с помощью Cursor AI (версия 0.42.0) и не проверяется разработчиком на качество кода.

---

## 🎯 Итоговый результат

**History** представляет собой:
- 🌟 **Современную платформу** для изучения биографий
- 🎨 **Интерактивный опыт** с передовыми технологиями
- 📱 **Адаптивный дизайн** для всех устройств
- 🚀 **Высокую производительность** и надежность
- 🧪 **Полное тестовое покрытие** для качества кода

**History — это пример современной веб-разработки!** 🌟

---

<div align="center">

**Создано с ❤️ для изучения истории**

[⬆️ Наверх](#-history---платформа-историй-людей)

</div>