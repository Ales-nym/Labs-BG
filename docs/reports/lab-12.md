# ЛР12 — Интеграция Vue + ASP.NET Core + PostgreSQL

- Стенд: Vue 5173, API 5000, PostgreSQL 5432.
- CORS разрешён только для http://localhost:5173.
- Сценарий: сотрудник создаёт → админ назначает → исполнитель ставит InProgress.
- Один id проверен в UI, Network и SQL.
- После перезапуска API запись сохраняется.
- Тестовые учётки: employee / employee123 (Customer), admin / admin123 (Admin).