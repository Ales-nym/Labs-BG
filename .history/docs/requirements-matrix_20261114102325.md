# Матрица требований (связь с ЛР1)

| Требование ЛР1 (Критерий GWT) | Поле или сущность | Запрос API | Критерий |
|---|---|---|---|
| Сотрудник создаёт заявку (статус New) | `Requests`, `title`, `systemId`, `description` | `POST /api/requests` | Критерий 1 |
| Администратор назначает исполнителя | `executorId` | `PATCH /api/requests/{id}/executor` | Критерий 2 |
| Администратор переводит в работу/закрывает | `status` (InProgress / Closed) | `PATCH /api/requests/{id}/status` | Критерий 3 |