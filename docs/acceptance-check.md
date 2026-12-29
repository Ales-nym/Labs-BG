# Acceptance check — ЛР12

Сценарий на развёрнутом стенде:

1. Принимающий входит под `employee` / `employee123`.
2. Создаёт заявку через UI (тема ≥ 5, systemId > 0, описание ≥ 10).
3. Под `admin` / `admin123` назначает исполнителя (из списка).
4. Исполнитель входит вторым пользователем.
5. Ставит статус `InProgress`.
6. Один и тот же `id` виден в UI, Network и SQL.
7. После перезапуска API запись остаётся.

Проверка одного id:
- UI: строка в списке с `id` / `number`.
- Network: `POST /api/requests` → `201`, в Response `id` и `number`.
- SQL: `SELECT id, number, title, status FROM requests WHERE id = ...;`
- Рестарт: остановить `dotnet run`, запустить снова, `GET /api/requests/{id}` → та же запись.