# ЛР11 — Авторизация, роли и защита

- POST /api/requests без входа → 401.
- POST /api/requests под employee → 201.
- PATCH /api/requests/1/executor под employee → 403.
- PATCH /api/requests/1/executor под admin → 200.
- Пароли в таблице users хранятся в виде хеша (PasswordHasher), не открытым текстом.
- XSS: заявка с description = <script>alert(1)</script> отображается в списке как текст, alert не появляется (используется {{ }}, не v-html).
- Учётные записи для проверки: employee / employee123, admin / admin123.