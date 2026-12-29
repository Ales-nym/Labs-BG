# Labs-BG

- Тема: 24. Учетная запись
- Студент: Куликова Алеся
- Группа: ТРИС-3-23
- Стек: Vue 3 + ASP.NET Core + PostgreSQL
- Статус: утверждена

## Документация (ЛР2)
- [Архитектура](docs/architecture.md)
- [Модель данных](docs/data-model.md)
- [Контракт API](docs/api-contract.md)
- [Матрица требований](docs/requirements-matrix.md)

## Запуск клиента (ЛР3)
Чтобы запустить фронтенд, нужен Node.js (LTS версия).
В терминале из корня репозитория выполните:
```bash
cd frontend
npm install
npm run dev
```
обычно выходит: http://localhost:5173

## Запуск backend (ЛР7)
cd backend
dotnet restore
dotnet run

- данные заявок пока в памяти, после перезапуска пропадут;
- `/health` проверяет только доступность процесса (liveness), а не создание заявки/

Коллекция запросов: `docs/api-collection/requests.postman_collection.json` (импортировать в Postman/Insomnia, базовый URL `http://localhost:5000`).

Пример конфигурации без секретов: `backend/appsettings.Development.json.example`.

# Учётные записи — заявки на доступ к информационным системам

Стек: Vue 3 + Vite, ASP.NET Core (.NET 8), PostgreSQL, EF Core.

## Запуск

### База
БД `requests_ef` и применение миграции:
```bash
cd backend
dotnet ef database update

## Коллекция API
Файл: `docs/api-collection/requests.postman_collection.json`.
Импортировать в Postman/Insomnia. Первый запрос — «Логин (employee)»: сохраняет токен в переменную `{{token}}`, остальные запросы используют его.