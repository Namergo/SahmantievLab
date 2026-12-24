# SahmantievLab

**Студент:** Сахмантиев Никита Русланович  
**Группа:** ТРИС-2-23  
**Тема:** Заявки на анализ рекламной кампании (ООО «Кинопоиск»)  
**Стек:** Vue 3 + ASP.NET Core 10 + PostgreSQL  
**Статус темы:** утверждена

## О проекте

Учебная информационная система для отдела маркетинга ООО «Кинопоиск». Система предназначена для создания заявок на анализ рекламных кампаний, назначения аналитиков и отслеживания статуса выполнения.

**Главный объект:** заявка на анализ рекламной кампании.  
**Справочник:** рекламная кампания.  
**Роли:** маркетолог, руководитель аналитики, аналитик.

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
│   ├── Controllers/
│   │   ├── AnalysisRequestsController.cs
│   │   └── AuthController.cs
│   ├── Data/
│   │   ├── .gitkeep
│   │   └── AppDbContext.cs
│   ├── Dtos/
│   │   ├── AssignAnalystDto.cs
│   │   ├── ChangeStatusDto.cs
│   │   ├── CreateAnalysisRequestDto.cs
│   │   └── LoginDto.cs
│   ├── Migrations/
│   │   ├── 20261222145631_InitialCreate.cs
│   │   ├── 20261222145631_InitialCreate.Designer.cs
│   │   ├── 20261222152610_AddAuthentication.cs
│   │   ├── 20261222152610_AddAuthentication.Designer.cs
│   │   └── AppDbContextModelSnapshot.cs
│   ├── Models/
│   │   ├── .gitkeep
│   │   ├── AnalysisRequest.cs
│   │   ├── AppUser.cs
│   │   └── Campaign.cs
│   ├── Properties/
│   │   └── launchSettings.json
│   ├── Services/
│   │   ├── IRequestService.cs
│   │   └── RequestService.cs
│   ├── appsettings.Development.json
│   ├── appsettings.json
│   ├── backend.csproj
│   ├── backend.http
│   └── Program.cs
│
├── docs/
│   ├── api-collection/
│   │   └── SahmantievLab.postman_collection.json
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
│   │   ├── lab-11-password-hash.png
│   │   ├── lab-11-status-200.png
│   │   ├── lab-11-xss.png
│   │   ├── lab-12-ui-created.png
│   │   ├── lab-12-network-post.png
│   │   ├── lab-12-ui-assigned.png
│   │   ├── lab-12-ui-inprogress.png
│   │   ├── lab-12-sql.png
│   │   ├── lab-12-restart.png
│   │   └── lab-12.md
│   │
│   ├── acceptance-check.md
│   ├── api-contract.md
│   ├── architecture.md
│   ├── data-model.md
│   ├── known-defects.md
│   ├── lab-01-requirements.md
│   ├── project-proposal.md
│   ├── requirements-matrix.md
│   └── role-matrix.md
│
└── frontend/
    ├── .vscode/
    │   └── extensions.json
    ├── public/
    │   └── favicon.ico
    ├── src/
    │   ├── api/
    │   │   ├── auth.js
    │   │   ├── mockRequests.js
    │   │   └── requests.js
    │   ├── components/
    │   │   ├── AppHeader.vue
    │   │   └── RequestTable.vue
    │   ├── pages/
    │   │   ├── Login.vue
    │   │   ├── RequestList.vue
    │   │   └── RequestNew.vue
    │   ├── App.vue
    │   ├── main.js
    │   ├── requestsStore.js
    │   └── router.js
    ├── .env.example
    ├── .gitignore
    ├── index.html
    ├── jsconfig.json
    ├── package-lock.json
    ├── package.json
    ├── README.md
    └── vite.config.js
```

## Технологии и требования

- Node.js 22.18 или новее в рамках поддерживаемого диапазона Vite.
- .NET SDK 10.
- PostgreSQL.
- pgAdmin 4 для управления базой данных.
- Vue 3 и Vite.
- ASP.NET Core Web API.
- Entity Framework Core и Npgsql.

## Подготовка базы данных

Для основной версии приложения используется база PostgreSQL:

`sahmantiev_lab10`

Создать её можно через pgAdmin 4 или выполнить SQL-команду:

```sql
CREATE DATABASE sahmantiev_lab10;
```

После создания базы необходимо настроить строку подключения через .NET User Secrets.

Открыть CMD:

```cmd
cd C:\Users\Nikita\Documents\GitHub\SahmantievLab\backend
```

Задать строку подключения, заменив `YOUR_PASSWORD` на локальный пароль PostgreSQL:

```cmd
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=sahmantiev_lab10;Username=postgres;Password=YOUR_PASSWORD"
```

Пароль хранится вне Git-репозитория и не должен размещаться в `appsettings.json` или других отслеживаемых Git файлах.

## Применение миграций

В каталоге backend выполнить:

```cmd
cd C:\Users\Nikita\Documents\GitHub\SahmantievLab\backend
dotnet restore
dotnet ef database update
```

Для работы команды `dotnet ef` должен быть установлен инструмент Entity Framework Core:

```cmd
dotnet tool install --global dotnet-ef --version 10.0.15
```

Миграции создают таблицы пользователей, рекламных кампаний и заявок. Тестовые пользователи и рекламные кампании добавляются через механизм начального заполнения данных.

## Запуск backend

В CMD:

```cmd
cd C:\Users\Nikita\Documents\GitHub\SahmantievLab\backend
dotnet run --launch-profile http
```

Backend доступен по адресу:

- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger
- Health: http://localhost:5000/health
- Info: http://localhost:5000/info

## Запуск frontend

Открыть второе окно CMD:

```cmd
cd C:\Users\Nikita\Documents\GitHub\SahmantievLab\frontend
copy .env.example .env
npm install
npm run dev
```

Клиент доступен по адресу:

http://localhost:5173

В файле `.env` указывается адрес API:

```text
VITE_API_BASE_URL=http://localhost:5000
```

Файл `.env` не добавляется в Git. Для передачи настроек используется `.env.example`.

Backend и frontend должны работать одновременно. На сервере разрешён CORS для origin `http://localhost:5173` с передачей credentials, необходимой для cookie-аутентификации.

## Учебные учётные записи

| Логин | Роль | Пароль |
|---|---|---|
| marketer | Маркетолог | Market123! |
| lead | Руководитель аналитики | Lead123! |
| analyst | Аналитик | Analyst123! |
| analyst2 | Аналитик | Analyst2_123! |

Пароли предназначены только для локальной учебной среды. В PostgreSQL сохраняются их хэшированные значения.

## Рекламные кампании

Тестовые рекламные кампании:

| ID | Название |
|---:|---|
| 1 | Осенняя рекламная кампания |
| 2 | Продвижение новых фильмов |

В текущей версии формы и таблицы заявки используют числовое значение `campaignId`. Отображение названий кампаний вместо идентификаторов зафиксировано как задача на дальнейшее улучшение интерфейса.

## Проверка сквозного сценария

1. Запустить PostgreSQL, backend и frontend.
2. Войти под `marketer`.
3. Создать заявку через форму Vue.js.
4. Проверить появление заявки в списке и ответ `201 Created` в Network.
5. Выйти и войти под `lead`.
6. Назначить исполнителем пользователя `analyst` (ID 3).
7. Выйти и войти под `analyst`.
8. Перевести назначенную заявку в статус `InProgress`.
9. Проверить ту же запись в PostgreSQL.
10. Перезапустить backend и убедиться, что заявка сохранилась.

SQL-запрос для проверки:

```sql
SELECT
    id,
    number,
    title,
    status,
    assignee_user_id
FROM analysis_requests
WHERE id = [ID ЗАЯВКИ];
```

Проверка трёх критериев приёмки подробно описана в `docs/acceptance-check.md`.

## API-методы

### Работа с заявками

| Метод | Маршрут | Назначение |
|---|---|---|
| GET | `/api/analysis-requests` | Получение списка заявок |
| GET | `/api/analysis-requests/{id}` | Получение заявки по ID |
| POST | `/api/analysis-requests` | Создание заявки |
| PATCH | `/api/analysis-requests/{id}/assignee` | Назначение аналитика |
| PATCH | `/api/analysis-requests/{id}/status` | Изменение статуса |

### Аутентификация

| Метод | Маршрут | Назначение |
|---|---|---|
| POST | `/api/auth/login` | Вход пользователя |
| GET | `/api/auth/me` | Получение текущего пользователя |
| POST | `/api/auth/logout` | Выход пользователя |

## Лабораторная работа № 8 – REST API

Реализован REST API для управления заявками на анализ рекламных кампаний. Добавлены операции создания, получения, назначения исполнителя и изменения статуса. Реализованы проверка данных, обработка ошибок и логирование.

Коллекция Postman: `docs/api-collection/SahmantievLab.postman_collection.json`.

Отчёт: `docs/reports/lab-08.md`.

## Лабораторная работа № 9 – PostgreSQL и SQL

Разработана структура базы данных PostgreSQL. Созданы таблицы пользователей, рекламных кампаний и заявок. Настроены первичные и внешние ключи, ограничения UNIQUE и CHECK, индексы. Подготовлены тестовые данные и SQL-запросы для фильтрации, сортировки, соединения и группировки.

SQL-скрипты находятся в каталоге `db/`.

Отчёт: `docs/reports/lab-09.md`.

## Лабораторная работа № 10 – Entity Framework Core

Backend подключён к PostgreSQL с использованием Entity Framework Core. Создан контекст `AppDbContext`, настроены сущности и связи. Сформирована и применена миграция `InitialCreate`. Реализовано постоянное хранение заявок.

Отчёт: `docs/reports/lab-10.md`.

## Лабораторная работа № 11 – Аутентификация и авторизация

Реализована cookie-аутентификация пользователей и разграничение доступа на основе ролей. Добавлено безопасное хэширование паролей. Аналитик может изменять статус только назначенной ему заявки. Проверены ответы 401 и 403 и защита интерфейса от XSS.

Матрица ролей: `docs/role-matrix.md`.

Отчёт: `docs/reports/lab-11.md`.

## Лабораторная работа № 12 – Сквозная сборка

Выполнено объединение Vue.js, ASP.NET Core Web API и PostgreSQL. Проверен единый сценарий создания заявки через UI, назначения аналитика и перевода заявки в работу. Совпадение данных подтверждено через Network и SQL. Проверено сохранение после перезапуска backend.

Результаты и критерии приёмки:
- `docs/acceptance-check.md`;
- `docs/reports/lab-12.md`;
- `docs/known-defects.md`.