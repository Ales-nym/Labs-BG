# ЛР10 — EF Core: сервер пишет в базу

- Пакеты EF Core и Npgsql установлены (8.0.11), dotnet-ef 8.0.11.
- Строка подключения хранится в user-secrets, пароль не в Git.
- Созданы модели RequestItem, SystemItem, User и AppDbContext.
- Миграция InitialCreate создана и применена к БД requests_ef.
- Рестарт-тест: POST создал запись id=1, number=A-101, title="Тест рестарта".
- После Ctrl+C и повторного dotnet run: GET /api/requests/1 → 200, та же запись.
- Таблицы в PostgreSQL: systems, users, requests, __EFMigrationsHistory.