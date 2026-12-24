-- ЛР9. Запросы к базе данных
-- Используются справочники ролей и статусов.

-- 1. Фильтрация: получение новых заявок
SELECT
    ar.number,
    ar.title,
    rs.code AS status,
    rs.display_name AS status_name
FROM analysis_requests ar
JOIN request_statuses rs ON rs.id = ar.status_id
WHERE rs.code = 'New';

-- 2. Сортировка: заявки от новых к старым
SELECT
    ar.number,
    ar.title,
    rs.display_name AS status_name,
    ar.created_at
FROM analysis_requests ar
JOIN request_statuses rs ON rs.id = ar.status_id
ORDER BY ar.created_at DESC;

-- 3. JOIN: заявки с названиями кампаний и статусов
SELECT
    ar.number,
    ar.title,
    c.name AS campaign_name,
    rs.display_name AS status_name
FROM analysis_requests ar
JOIN campaigns c ON c.id = ar.campaign_id
JOIN request_statuses rs ON rs.id = ar.status_id
ORDER BY ar.created_at DESC;

-- 4. GROUP BY: количество заявок по статусам
SELECT
    rs.code,
    rs.display_name,
    COUNT(ar.id) AS request_count
FROM request_statuses rs
LEFT JOIN analysis_requests ar ON ar.status_id = rs.id
GROUP BY rs.id, rs.code, rs.display_name
ORDER BY rs.id;

-- 5. Проверка пользователей и справочника ролей
SELECT
    u.id,
    u.full_name,
    u.login,
    r.name AS role
FROM users u
JOIN roles r ON r.id = u.role_id
ORDER BY u.id;