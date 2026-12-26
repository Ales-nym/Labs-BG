-- 1. Фильтр и сортировка
SELECT number, title, status, created_at
FROM requests
WHERE status = 'New'
ORDER BY created_at DESC;

-- 2. JOIN: название справочника, а не только system_id
SELECT r.number, r.title, s.name AS system_name, r.status
FROM requests AS r
JOIN systems AS s ON s.id = r.system_id
ORDER BY r.created_at DESC;

-- 3. GROUP BY
SELECT status, COUNT(*) AS count
FROM requests
GROUP BY status
ORDER BY status;