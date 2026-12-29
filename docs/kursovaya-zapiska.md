# Пояснительная записка

## Тема
Учётные записи: заявка на доступ к информационным системам.

## Стек
Vue 3 + Vite, ASP.NET Core (.NET 8), PostgreSQL, EF Core.

## Сущности
- Request — заявка (id, number, title, description, status_id, system_id, customer_id, executor_id, created_at).
- System — справочник информационных систем.
- User — пользователь (login, password_hash, role_id).
- Role, Status — справочники.

## Роли
- Customer (сотрудник): создаёт заявки, видит свои/назначенные.
- Admin: видит все, назначает исполнителя, меняет статус.

## Запуск
См. README.

## Ограничения
См. known-defects.md.