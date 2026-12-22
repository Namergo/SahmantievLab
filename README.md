# SahmantievLab

**Студент:** Сахмантиев Никита Русланович  
**Группа:** ТРИС-2-23  
**Тема:** Заявки на анализ рекламной кампании (ООО «Кинопоиск»)  
**Стек:** Vue 3 + ASP.NET Core + PostgreSQL  
**Статус темы:** утверждена

## О проекте

Учебная информационная система для отдела маркетинга ООО «Кинопоиск». Система позволяет создавать заявки на анализ рекламных кампаний, назначать аналитиков и отслеживать статус выполнения.

**Главный объект:** заявка на анализ рекламной кампании.  
**Справочник:** рекламная кампания.  
**Роли:** маркетолог (создаёт заявки), руководитель аналитики (назначает исполнителей), аналитик (изменяет статус назначенной заявки).

## Структура проекта

```text
SahmantievLab/
├── README.md
├── .gitignore
│
├── db/
│   ├── schema.sql
│   ├── seed.sql
│   └── queries.sql
│
├── backend/
│   ├── Auth/
│   │   └── DbSeeder.cs
│   │
│   ├── Controllers/
│   │   ├── AnalysisRequestsController.cs
│   │   └── AuthController.cs
│   │
│   ├── Data/
│   │   ├── .gitkeep
│   │   └── AppDbContext.cs
│   │
│   ├── Dtos/
│   │   ├── AssignAnalystDto.cs
│   │   ├── ChangeStatusDto.cs
│   │   ├── CreateAnalysisRequestDto.cs
│   │   └── LoginDto.cs
│   │
│   ├── Migrations/
│   │   ├── 20261222145631_InitialCreate.cs
│   │   ├── 20261222145631_InitialCreate.Designer.cs
│   │   ├── *_AddAuthentication.cs
│   │   ├── *_AddAuthentication.Designer.cs
│   │   └── AppDbContextModelSnapshot.cs
│   │
│   ├── Models/
│   │   ├── .gitkeep
│   │   ├── AnalysisRequest.cs
│   │   ├── AppUser.cs
│   │   └── Campaign.cs
│   │
│   ├── Properties/
│   │   └── launchSettings.json
│   │
│   ├── Services/
│   │   ├── IRequestService.cs
│   │   └── RequestService.cs
│   │
│   ├── appsettings.Development.json
│   ├── appsettings.json
│   ├── backend.csproj
│   ├── backend.http
│   └── Program.cs
│
├── docs/
│   ├── api-collection/
│   │   └── SahmantievLab.postman_collection.json
│   │
│   ├── reports/
│   │   ├── lab-04-new.png
│   │   ├── lab-04.md
│   │   ├── lab-05-f5.png
│   │   ├── lab-05-fail.png
│   │   ├── lab-05-success.png
│   │   ├── lab-05.md
│   │   ├── lab-06.md
│   │   ├── lab-07.md
│   │   ├── lab-08-error-500.png
│   │   ├── lab-08-error-log.png
│   │   ├── lab-08-get-404.png
│   │   ├── lab-08-get-list-200.png
│   │   ├── lab-08-get-one-200.png
│   │   ├── lab-08-patch-409.png
│   │   ├── lab-08-patch-assignee-200.png
│   │   ├── lab-08-patch-closed-200.png
│   │   ├── lab-08-patch-inprogress-200.png
│   │   ├── lab-08-patch-invalid-transition-409.png
│   │   ├── lab-08-post-201.png
│   │   ├── lab-08-post-400.png
│   │   ├── lab-08.md
│   │   ├── lab-09-check-constraint.png
│   │   ├── lab-09-filter.png
│   │   ├── lab-09-group.png
│   │   ├── lab-09-join.png
│   │   ├── lab-09-sort.png
│   │   ├── lab-09.md
│   │   ├── lab-10-restart.png
│   │   ├── lab-10.md
│   │   ├── lab-11-401-guest.png
│   │   ├── lab-11-403-marketer-assign.png
│   │   ├── lab-11-403-foreign.png
│   │   ├── lab-11-assign-200.png
│   │   ├── lab-11-status-200.png
│   │   ├── lab-11-password-hash.png
│   │   ├── lab-11-xss.png
│   │   └── lab-11.md
│   │
│   ├── api-contract.md
│   ├── architecture.md
│   ├── data-model.md
│   ├── lab-01-requirements.md
│   ├── project-proposal.md
│   ├── requirements-matrix.md
│   └── role-matrix.md
│
└── frontend/
    ├── .vscode/
    │   └── extensions.json
    │
    ├── public/
    │   └── favicon.ico
    │
    ├── src/
    │   ├── api/
    │   │   ├── auth.js
    │   │   ├── mockRequests.js
    │   │   └── requests.js
    │   │
    │   ├── components/
    │   │   ├── AppHeader.vue
    │   │   └── RequestTable.vue
    │   │
    │   ├── pages/
    │   │   ├── Login.vue
    │   │   ├── RequestList.vue
    │   │   └── RequestNew.vue
    │   │
    │   ├── App.vue
    │   ├── main.js
    │   ├── requestsStore.js
    │   └── router.js
    │
    ├── .env.example
    ├── .gitignore
    ├── index.html
    ├── jsconfig.json
    ├── package-lock.json
    ├── package.json
    ├── README.md
    └── vite.config.js
```

В именах файлов миграции `AddAuthentication` символ `*` обозначает автоматически сформированную Entity Framework Core временную метку.

## Запуск клиента

Для запуска frontend необходимо открыть CMD и выполнить:

```cmd
cd frontend
npm install
npm run dev
```

После запуска открыть адрес Vite:

http://localhost:5173

## Запуск backend

В отдельном окне CMD выполнить:

```cmd
cd backend
dotnet restore
dotnet run
```

Основные адреса:

- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger
- Health: http://localhost:5000/health
- Info: http://localhost:5000/info

Для полноценной работы системы backend и frontend должны быть запущены одновременно.

## Лабораторная работа № 8 – REST API

В рамках лабораторной работы реализован REST API для управления заявками на анализ рекламных кампаний.

### Доступные API-методы

| Метод | Маршрут | Назначение |
|---|---|---|
| POST | `/api/analysis-requests` | Создание заявки |
| GET | `/api/analysis-requests` | Получение списка заявок |
| GET | `/api/analysis-requests/{id}` | Получение заявки по ID |
| PATCH | `/api/analysis-requests/{id}/assignee` | Назначение аналитика |
| PATCH | `/api/analysis-requests/{id}/status` | Изменение статуса |

Для проверки API через Postman подготовлена коллекция запросов:

`docs/api-collection/SahmantievLab.postman_collection.json`

Реализована обработка ошибок с использованием глобального обработчика исключений. Информация об ошибках записывается в консоль backend, а клиент получает безопасный ответ.

В последующих лабораторных работах API был дополнен постоянным хранением данных в PostgreSQL, а также механизмами аутентификации и авторизации пользователей.

## Лабораторная работа № 9 – PostgreSQL и SQL

Для хранения данных разработана отдельная учебная база PostgreSQL `sahmantiev_lab9`.

В каталоге `db/` находятся SQL-скрипты:

- `schema.sql` – создание таблиц, связей, ограничений и индексов;
- `seed.sql` – добавление тестовых пользователей, рекламных кампаний и заявок;
- `queries.sql` – запросы для фильтрации, сортировки, соединения таблиц и группировки данных.

Для проверки использовался pgAdmin 4. Реализованы ограничения первичных и внешних ключей, уникальность номера заявки и проверка допустимых статусов.

## Лабораторная работа № 10 – Entity Framework Core и PostgreSQL

В рамках лабораторной работы сервер ASP.NET Core подключён к PostgreSQL с использованием Entity Framework Core.

### Основные изменения

- Создан контекст базы данных `AppDbContext`.
- Настроены сущности пользователей, рекламных кампаний и заявок.
- Реализованы связи, ограничения и индексы.
- Создана и применена миграция `InitialCreate`.
- Сервис `RequestService` переведён с хранения данных в памяти на PostgreSQL.
- Реализовано постоянное сохранение данных при перезапуске backend.

### Миграции

Файлы миграций находятся в каталоге `backend/Migrations/`.

Для применения миграций используется команда:

```cmd
cd backend
dotnet ef database update
```

### Хранение подключения

Строка подключения к PostgreSQL хранится локально через .NET User Secrets. Пароли и параметры локального подключения к базе данных в репозитории не размещаются.

Для данной лабораторной работы используется база `sahmantiev_lab10`, отдельная от учебной базы ЛР9.

### Проверка сохранения данных

После создания заявки через REST API выполнен перезапуск backend. Повторный GET-запрос подтвердил, что запись сохранилась в PostgreSQL.

## Лабораторная работа № 11 – Аутентификация и авторизация

В рамках лабораторной работы реализована аутентификация пользователей и разграничение прав доступа на основе ролей.

### Аутентификация

Для входа пользователей применяется Cookie Authentication средствами ASP.NET Core.

Реализованы следующие методы:

| Метод | Маршрут | Назначение |
|---|---|---|
| POST | `/api/auth/login` | Вход пользователя |
| GET | `/api/auth/me` | Получение информации о текущем пользователе |
| POST | `/api/auth/logout` | Выход пользователя |

Для хранения паролей используется `PasswordHasher` из ASP.NET Core Identity. В базе данных сохраняются хэшированные значения паролей, а не исходные пароли.

Аутентификационная cookie настроена с параметрами `HttpOnly` и ограниченным сроком действия.

### Разграничение прав доступа

В системе реализована ролевая модель:

| Роль | Разрешённые действия |
|---|---|
| Marketer | Создание заявок |
| AnalyticsLead | Назначение аналитиков |
| Analyst | Изменение статуса назначенной заявки |

Аналитик может изменять статус только той заявки, которая назначена именно ему.

Описание ролей и разрешений приведено в файле `docs/role-matrix.md`.

### Проверка безопасности

В ходе тестирования проверены:

- Возврат `401 Unauthorized` при попытке выполнения защищённой операции без авторизации.
- Возврат `403 Forbidden` при попытке выполнения операции пользователем без необходимых прав.
- Запрет изменения заявки, назначенной другому аналитику.
- Успешное назначение исполнителя руководителем аналитиков.
- Успешное изменение статуса заявки назначенным аналитиком.
- Хранение паролей в виде хэшей в PostgreSQL.
- Безопасное отображение пользовательского HTML-содержимого в интерфейсе Vue.js без выполнения JavaScript-кода.

Отчёт с результатами тестирования и скриншотами находится в файле:

`docs/reports/lab-11.md`