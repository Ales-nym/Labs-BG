-- 1. Фильтр и сортировка
SELECT r.number, r.title, s.code AS status, r.created_at
FROM requests r
JOIN statuses s ON s.id = r.status_id
WHERE s.code = 'New'
ORDER BY r.created_at DESC;

-- 2. JOIN: название справочника
SELECT r.number, r.title, sys.name AS system_name, st.code AS status
FROM requests r
JOIN systems sys ON sys.id = r.system_id
JOIN statuses st ON st.id = r.status_id
ORDER BY r.created_at DESC;

-- 3. GROUP BY
SELECT st.code AS status, COUNT(*) AS count
FROM requests r
JOIN statuses st ON st.id = r.status_id
GROUP BY st.code
ORDER BY st.code;