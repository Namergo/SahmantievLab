
# API. Тема: Заявки на анализ рекламной кампании

Базовый адрес: `http://localhost:5000`

## Передача пользователя

Для POST и PATCH используется HTTP-заголовок `X-User-Id`.

Заголовок содержит идентификатор текущего пользователя.
Например:
- `X-User-Id: 1` – автор заявки;
- `X-User-Id: 2` – руководитель аналитики;
- `X-User-Id: 3` – назначенный аналитик.

Идентификаторы используются как учебные значения. Полноценная авторизация пока не реализована.

## Таблица запросов

| Метод и путь | Тело | Успех | Ошибка |
| :--- | :--- | :--- | :--- |
| GET /api/analysis-requests | Нет | 200, массив | Нет |
| GET /api/analysis-requests/{id} | Нет | 200, объект | 404 |
| POST /api/analysis-requests | CreateAnalysisRequestDto | 201 | 400 |
| PATCH /api/analysis-requests/{id}/assignee | assigneeUserId | 200 | 400, 404, 409 |
| PATCH /api/analysis-requests/{id}/status | status | 200 | 400, 404, 409 |

## Создание заявки

POST `/api/analysis-requests`

Заголовки:
`Content-Type: application/json`
`X-User-Id: 1`

Тело:

```json
{
  "title": "Анализ эффективности баннерной рекламы",
  "campaignId": 2,
  "description": "Проверить CTR и конверсию за сентябрь 2026"
}
```

Ответ 201:

```json
{
  "id": 1,
  "number": "А-104",
  "status": "New"
}
```

Клиент не передаёт `id`, `number`, `status`,
`createdByUserId` и `assigneeUserId`.

## Получение заявок

GET `/api/analysis-requests`

Возвращает массив заявок. Если записей нет, возвращается `[]`.

GET `/api/analysis-requests/{id}`

Возвращает одну заявку либо 404.

## Назначение аналитика

PATCH `/api/analysis-requests/{id}/assignee`

Заголовок: `X-User-Id: 2`

Тело:

```json
{
  "assigneeUserId": 3
}
```

Назначение возможно, пока заявка имеет статус `New`.

## Изменение статуса

PATCH `/api/analysis-requests/{id}/status`

Заголовок: `X-User-Id: 3`

Тело:

```json
{
  "status": "InProgress"
}
```

Пользователь может менять статус только заявки,
назначенной на его идентификатор.

Допустимые переходы:
- New → InProgress
- New → Cancelled
- InProgress → Closed
- InProgress → Cancelled

Повторное изменение завершённой заявки или недопустимый переход возвращает 409.

## Коды ответов

- 201 Created – заявка создана.
- 200 OK – запрос успешно выполнен.
- 400 Bad Request – неправильные данные или отсутствующий идентификатор пользователя.
- 404 Not Found – заявка не найдена.
- 409 Conflict – конфликт назначения или изменения статуса.

## Ограничения

Данные хранятся в памяти приложения и удаляются после перезапуска backend.
Постоянное хранение в PostgreSQL будет реализовано на следующем этапе.
