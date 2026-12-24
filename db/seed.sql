-- ЛР9. Наполнение базы тестовыми данными
-- Использовать только в отдельной учебной базе данных.

TRUNCATE TABLE
    analysis_requests,
    campaigns,
    users,
    request_statuses,
    roles
RESTART IDENTITY CASCADE;

-- Роли
INSERT INTO roles (name) VALUES
('Marketer'),
('AnalyticsLead'),
('Analyst');

-- Статусы
INSERT INTO request_statuses (code, display_name) VALUES
('New', 'Новая'),
('InProgress', 'В работе'),
('Closed', 'Завершена'),
('Cancelled', 'Отменена');

-- Рекламные кампании
INSERT INTO campaigns (name) VALUES
('Осенняя рекламная кампания'),
('Продвижение новых фильмов');

-- Пользователи.
-- Хэши паролей формируются DbSeeder через ASP.NET PasswordHasher
-- при запуске backend, если password_hash пустой.
INSERT INTO users (full_name, login, password_hash, role_id) VALUES
(
    'Иван Петров',
    'marketer',
    '',
    (SELECT id FROM roles WHERE name = 'Marketer')
),
(
    'Алексей Смирнов',
    'lead',
    '',
    (SELECT id FROM roles WHERE name = 'AnalyticsLead')
),
(
    'Дмитрий Иванов',
    'analyst',
    '',
    (SELECT id FROM roles WHERE name = 'Analyst')
),
(
    'Елена Орлова',
    'analyst2',
    '',
    (SELECT id FROM roles WHERE name = 'Analyst')
);

-- Заявки
INSERT INTO analysis_requests
(
    number,
    title,
    description,
    campaign_id,
    status_id,
    created_by_user_id,
    assignee_user_id,
    created_at
)
VALUES
(
    'А-101',
    'Анализ баннерной рекламы',
    'Проверить CTR рекламных баннеров',
    1,
    (SELECT id FROM request_statuses WHERE code = 'New'),
    1,
    NULL,
    CURRENT_TIMESTAMP - INTERVAL '1 day'
),
(
    'А-102',
    'Анализ контекстной рекламы',
    'Оценить конверсию рекламной кампании',
    2,
    (SELECT id FROM request_statuses WHERE code = 'InProgress'),
    1,
    3,
    CURRENT_TIMESTAMP - INTERVAL '2 days'
),
(
    'А-103',
    'Анализ видеорекламы',
    'Оценить эффективность видеоматериалов',
    1,
    (SELECT id FROM request_statuses WHERE code = 'Closed'),
    1,
    3,
    CURRENT_TIMESTAMP - INTERVAL '3 days'
),
(
    'А-104',
    'Анализ рекламных публикаций',
    'Проверить результаты рекламных публикаций',
    2,
    (SELECT id FROM request_statuses WHERE code = 'Cancelled'),
    1,
    3,
    CURRENT_TIMESTAMP - INTERVAL '4 days'
);