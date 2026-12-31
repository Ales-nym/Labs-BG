# Labs-BG — Учётные записи

- Тема: 24. Учётная запись
- Студент: Куликова Алеся
- Группа: ТРИС-3-23
- Стек: Vue 3 + Vite, ASP.NET Core (.NET 8), PostgreSQL, EF Core
- Статус: утверждена

## Документация
- [Архитектура](docs/architecture.md)
- [Модель данных](docs/data-model.md)
- [Контракт API](docs/api-contract.md)
- [Матрица требований](docs/requirements-matrix.md)
- [Матрица ролей](docs/role-matrix.md)
- [Приёмка](docs/acceptance-check.md)
- [Известные ограничения](docs/known-defects.md)

## Требования
- .NET SDK 8
- Node.js (LTS)
- PostgreSQL (локально, порт 5432)

## База данных
Создайте БД `access_it` (или используйте существующую):
```bash
createdb -U postgres access_it