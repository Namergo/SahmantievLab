# Модель данных. Тема: Заявки на анализ рекламной кампании

## Сущности

### AnalysisRequest – заявка на анализ

| Поле | Тип | Описание |
|---|---|---|
| id | int, PK | Машинный идентификатор |
| number | string, UNIQUE | Уникальный номер заявки |
| title | string | Заголовок, 5–80 символов |
| description | string | Описание, 10–500 символов |
| statusId | int, FK | Ссылка на справочник статусов |
| campaignId | int, FK | Ссылка на рекламную кампанию |
| createdByUserId | int, FK | Идентификатор создателя |
| assigneeUserId | int, FK, nullable | Идентификатор назначенного аналитика |

### Campaign – рекламная кампания

| Поле | Тип | Описание |
|---|---|---|
| id | int, PK | Идентификатор кампании |
| name | string, UNIQUE | Название кампании |

### AppUser – пользователь

| Поле | Тип | Описание |
|---|---|---|
| id | int, PK | Идентификатор пользователя |
| fullName | string | ФИО пользователя |
| login | string, UNIQUE | Логин |
| passwordHash | string | Хэш пароля |
| roleId | int, FK | Ссылка на справочник ролей |

### AppRole – справочник ролей

| Поле | Тип | Описание |
|---|---|---|
| id | int, PK | Идентификатор роли |
| name | string, UNIQUE | Код роли |

Справочник содержит роли:

- Marketer – маркетолог;
- AnalyticsLead – руководитель аналитики;
- Analyst – аналитик.

### RequestStatus – справочник статусов

| Поле | Тип | Описание |
|---|---|---|
| id | int, PK | Идентификатор статуса |
| code | string, UNIQUE | Машинный код статуса |
| displayName | string | Отображаемое название |

Справочник содержит статусы:

| Код | Название |
|---|---|
| New | Новая |
| InProgress | В работе |
| Closed | Завершена |
| Cancelled | Отменена |

## ER-модель

```text
[AppRole] 1 ───< [AppUser]

[AppUser] 1 ───< [AnalysisRequest] (createdByUserId)
[AppUser] 1 ───< [AnalysisRequest] (assigneeUserId)

[Campaign] 1 ───< [AnalysisRequest]

[RequestStatus] 1 ───< [AnalysisRequest]