-- ЛР9. Запросы к базе данных

-- 1. Фильтрация: получение новых заявок
SELECT number, title, status
FROM analysis_requests
WHERE status = 'New';

-- 2. Сортировка: заявки от новых к старым
SELECT number, title, status, created_at
FROM analysis_requests
ORDER BY created_at DESC;

-- 3. JOIN: получение заявок вместе с названиями кампаний
SELECT
    ar.number,
    ar.title,
    c.name AS campaign_name,
    ar.status
FROM analysis_requests AS ar
JOIN campaigns AS c
    ON c.id = ar.campaign_id
ORDER BY ar.created_at DESC;

-- 4. GROUP BY: подсчёт заявок по статусам
SELECT
    status,
    COUNT(*) AS request_count
FROM analysis_requests
GROUP BY status
ORDER BY status;
