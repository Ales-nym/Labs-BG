# Архитектура web-ИС семестра

## Схема из трёх узлов

```text
[ Браузер (Клиент) ]           [ Сервер (Бэкенд) ]           [ База данных ]
       Vue 3 + Vite    ──HTTP──>    ASP.NET Core    ──SQL──>     PostgreSQL
     localhost:5173    <──JSON───   localhost:5000   <──Data──  обычно :5432