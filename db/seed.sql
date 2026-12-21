-- ЛР9. Наполнение базы тестовыми данными

-- Очистка данных перед повторным заполнением
TRUNCATE TABLE analysis_requests, campaigns, users RESTART IDENTITY;

-- Пользователи
INSERT INTO users (full_name, role) VALUES
('Иван Петров', 'Marketer'),
('Алексей Смирнов', 'AnalyticsLead'),
('Дмитрий Иванов', 'Analyst');

-- Рекламные кампании
INSERT INTO campaigns (name) VALUES
('Осенняя рекламная кампания'),
('Продвижение новых фильмов');

-- Заявки на анализ
INSERT INTO analysis_requests
(number, title, description, campaign_id, status,
 created_by_user_id, assignee_user_id, created_at)
VALUES
(
    'А-101',
    'Анализ баннерной рекламы',
    'Проверить CTR рекламных баннеров',
    1,
    'New',
    1,
    NULL,
    CURRENT_TIMESTAMP - INTERVAL '1 day'
),
(
    'А-102',
    'Анализ контекстной рекламы',
    'Оценить конверсию рекламной кампании',
    2,
    'InProgress',
    1,
    3,
    CURRENT_TIMESTAMP - INTERVAL '2 days'
),
(
    'А-103',
    'Анализ видеорекламы',
    'Оценить эффективность видеоматериалов',
    1,
    'Closed',
    1,
    3,
    CURRENT_TIMESTAMP - INTERVAL '3 days'
),
(
    'А-104',
    'Анализ рекламных публикаций',
    'Проверить результаты рекламных публикаций',
    2,
    'Cancelled',
    1,
    3,
    CURRENT_TIMESTAMP - INTERVAL '4 days'
);
