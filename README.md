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
├── backend/
│   ├── Controllers/
│   │   └── AnalysisRequestsController.cs
│   ├── Data/
│   ├── Dtos/
│   │   ├── AssignAnalystDto.cs
│   │   ├── ChangeStatusDto.cs
│   │   └── CreateAnalysisRequestDto.cs
│   ├── Models/
│   │   └── AnalysisRequest.cs
│   ├── Services/
│   │   ├── IRequestService.cs
│   │   └── RequestService.cs
│   ├── Properties/
│   ├── Program.cs
│   └── backend.csproj
│
├── docs/
│   ├── api-collection/
│   │   └── SahmantievLab.postman_collection.json
│   ├── reports/
│   │   ├── lab-04.md
│   │   ├── lab-05.md
│   │   ├── lab-06.md
│   │   ├── lab-07.md
│   │   └── lab-08.md
│   ├── project-proposal.md
│   ├── lab-01-requirements.md
│   ├── architecture.md
│   ├── data-model.md
│   ├── api-contract.md
│   └── requirements-matrix.md
│
└── frontend/
    ├── src/
    │   ├── api/
    │   ├── components/
    │   ├── pages/
    │   ├── router.js
    │   ├── requestsStore.js
    │   ├── App.vue
    │   └── main.js
    ├── package.json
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
