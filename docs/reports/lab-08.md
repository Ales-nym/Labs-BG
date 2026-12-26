# REST заявок в памяти

- POST /api/requests с корректными данными → 201, status New, есть id и number
- POST с title = abc → 400
- GET /api/requests/999 → 404
- PATCH /api/requests/1/status с InProgress без исполнителя → 409
- PATCH /api/requests/1/executor → 200
- PATCH /api/requests/1/status после назначения → 200
- DELETE отсутствует
- Данные хранятся в памяти, после перезапуска пропадают (ожидаемо для ЛР8)
- Коллекция запросов лежит в docs/api-collection/