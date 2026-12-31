# Пояснительная записка

## Тема
Учётные записи: заявка на доступ к информационным системам.

## Стек
Vue 3 + Vite, ASP.NET Core (.NET 8), PostgreSQL, EF Core.

## Сущности
- Request — заявка (id, number, title, description, status_id, system_id, customer_id, executor_id, created_at).
- System — справочник информационных систем.
- User — пользователь (login, password_hash, role_id).
- Role — справочник ролей (Admin, Employee, User).
- Status — справочник статусов (New, InProgress, Resolved, Closed).

## Роли и права
- User — создаёт заявки, видит только созданные; статус не меняет.
- Employee — видит назначенные на него; меняет статус на InProgress/Resolved только у своих заявок.
- Admin — видит все заявки; назначает исполнителя (только Employee); меняет статус любой заявки на New/Closed.

## Запуск
См. README.

## Ограничения
См. known-defects.md.