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
**Роли:** маркетолог (создаёт), руководитель аналитики (назначает), аналитик (меняет статус).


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
│   ├── Controllers/
│   │   └── AnalysisRequestsController.cs
│   ├── Data/
│   │   └── AppDbContext.cs
│   ├── Dtos/
│   │   ├── AssignAnalystDto.cs
│   │   ├── ChangeStatusDto.cs
│   │   └── CreateAnalysisRequestDto.cs
│   ├── Migrations/
│   │   ├── 20261222145631_InitialCreate.cs
│   │   ├── 20261222145631_InitialCreate.Designer.cs
│   │   └── AppDbContextModelSnapshot.cs
│   ├── Models/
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
│   │   └── lab-09.md
│   ├── api-contract.md
│   ├── architecture.md
│   ├── data-model.md
│   ├── lab-01-requirements.md
│   ├── project-proposal.md
│   └── requirements-matrix.md
│
└── frontend/
    ├── .vscode/
    │   └── extensions.json
    ├── public/
    │   └── favicon.ico
    ├── src/
    │   ├── api/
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


## Запуск клиента (ЛР3)

```bash
cd frontend
npm install
npm run dev
```

Открыть адрес Vite, обычно http://localhost:5173.

## Запуск backend (ЛР7)

```bash
cd backend
dotnet restore
dotnet run
```

- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger
- Health: http://localhost:5000/health
- Info: http://localhost:5000/info


## Лабораторная работа № 8 – REST API

В рамках лабораторной работы реализован REST API для управления заявками на анализ рекламных кампаний.

### Запуск backend

Перейти в каталог backend и выполнить команду:

```powershell
cd backend
dotnet run
```

После запуска адрес приложения и порт отображаются в терминале. Swagger доступен по адресу `/swagger` на указанном адресе backend.

### Доступные API-методы

| Метод | Маршрут | Назначение |
|---|---|---|
| POST | `/api/analysis-requests` | Создание заявки |
| GET | `/api/analysis-requests` | Получение списка заявок |
| GET | `/api/analysis-requests/{id}` | Получение заявки по ID |
| PATCH | `/api/analysis-requests/{id}/assignee` | Назначение аналитика |
| PATCH | `/api/analysis-requests/{id}/status` | Изменение статуса |

Для запросов, изменяющих данные, используется заголовок `X-User-Id`. При отправке JSON также необходимо указывать `Content-Type: application/json`.

### Проверка через Postman

Коллекция запросов находится в файле:

`docs/api-collection/SahmantievLab.postman_collection.json`

Для проверки необходимо импортировать этот файл в Postman и выбрать соответствующее окружение или настроить переменную `baseUrl` с адресом запущенного backend.

### Особенности хранения данных

Данные заявок хранятся в оперативной памяти приложения. После перезапуска backend они очищаются. Постоянное хранение данных в рамках данной лабораторной работы не реализовано.

### Обработка ошибок

Для непредвиденных исключений настроен глобальный обработчик. Информация об ошибках записывается в консоль backend, а клиент получает безопасный ответ с кодом `500`.


## Лабораторная работа № 9 – PostgreSQL и SQL

Для хранения данных разработана отдельная учебная база PostgreSQL `sahmantiev_lab9`.

В каталоге `db/` находятся SQL-скрипты:

- `schema.sql` – создание таблиц, связей, ограничений и индексов;
- `seed.sql` – добавление тестовых пользователей, рекламных кампаний и заявок;
- `queries.sql` – запросы для фильтрации, сортировки, соединения таблиц и группировки данных.

Для проверки использовался pgAdmin 4. Реализованы ограничения первичных и внешних ключей, уникальность номера заявки и проверка допустимых статусов.

Пароли и параметры локального подключения к базе данных в репозитории не хранятся.

## Лабораторная работа № 10 – Entity Framework Core и PostgreSQL

В рамках лабораторной работы сервер ASP.NET Core подключён к PostgreSQL с использованием Entity Framework Core.

### Основные изменения

- Создан контекст базы данных AppDbContext.
- Настроены сущности пользователей, рекламных кампаний и заявок.
- Реализованы связи, ограничения и индексы.
- Создана и применена миграция InitialCreate.
- Сервис RequestService переведён с хранения данных в памяти на PostgreSQL.

### Миграции

Файлы миграций находятся в каталоге `backend/Migrations/`.

Для применения миграций используется команда:

```bash
cd backend
dotnet ef database update
```

### Хранение подключения

Строка подключения к PostgreSQL хранится локально через .NET User Secrets. Настоящие пароли в репозитории не размещаются.

### Проверка сохранения данных

После создания заявки через REST API выполнен перезапуск backend. Повторный GET-запрос подтвердил, что запись сохранилась в PostgreSQL.
