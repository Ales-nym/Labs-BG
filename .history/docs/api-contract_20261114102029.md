# Контракт HTTP API

## Таблица методов

| Метод и путь | Тело | Успех | Возможная ошибка |
|---|---|---|---|
| `GET /api/requests` | — | `200`, массив или `[]` | — |
| `GET /api/requests/{id}` | — | `200`, объект | `404` |
| `POST /api/requests` | `title`, `systemId`, `description` | `201`, `id`, `number`, `status: New` | `400` |
| `PATCH /api/requests/{id}/executor` | `executorId` | `200` | `404` |
| `PATCH /api/requests/{id}/status` | `status` | `200` | `404`, `409` |

**Важное примечание:** 
Клиент **не** присылает при создании `id`, `number`, `status` и исполнителя. Эти поля определяет сервер. 
Удаление (`DELETE`), вместо этого просто смена статуса на `Cancelled`.

## Пример тела запроса (POST)
```json
{
  "title": "Доступ к 1С",
  "systemId": 2,
  "description": "Для работы с бухгалтерской отчётностью"
}