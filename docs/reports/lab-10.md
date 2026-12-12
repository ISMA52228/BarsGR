# Отчёт по лабораторной работе 10

## Студент
Тухватуллин Исмиал

## Группа
ТРИС-3-23

## Тема
Подключение ASP.NET Core Web API к PostgreSQL с использованием Entity Framework Core.

## Цель работы
Перевести хранение кредитных заявок с оперативной памяти приложения на PostgreSQL. После создания записи через API данные должны оставаться доступными после перезапуска сервера.

## Согласование модели с SQL-схемой ЛР9
В проекте используется схема из `db/schema.sql`:

| C# | PostgreSQL |
|---|---|
| `Id` | `id` |
| `Number` | `number` |
| `Title` | `title` |
| `Description` | `description` |
| `CreditProductId` | `credit_product_id` |
| `Status` | `status` |
| `CreatedAt` | `created_at` |
| `CreatedByUserId` | `created_by_user_id` |
| `AssigneeId` | `assignee_id` |

Справочники представлены сущностями `User` и `CreditProduct`. Связи и ограничения настроены в `AppDbContext`. Название поля исполнителя оставлено `AssigneeId`, поскольку именно `assignee_id` определено в SQL-схеме ЛР9.

## Реализация
- Добавлен PostgreSQL-провайдер Npgsql и пакет EF Core Design.
- Создан `AppDbContext` с явной настройкой таблиц, столбцов, ограничений, индексов и внешних ключей.
- Добавлены сущности пользователей, кредитных продуктов и кредитных заявок.
- Подключение читается из `ConnectionStrings:Default`; пароль должен храниться в локальном User Secrets.
- Реализованы GET списка, GET по идентификатору, POST создания, PATCH назначения аналитика и PATCH изменения статуса.
- Удаление заявок через API не реализовано.
- Для изменения статуса проверяются допустимые переходы; конфликт возвращается с кодом 409.

## Миграции и проверка PostgreSQL
Миграции EF Core необходимо создать командой `dotnet ef migrations add InitialCreate` из папки backend и применить командой `dotnet ef database update`. Каталог `Migrations` должен быть добавлен в Git.

## Проверка сохранения после перезапуска
После настройки PostgreSQL и применения миграции необходимо:
1. Запустить API.
2. Создать заявку POST-запросом и записать её `id`, `number` и `title`.
3. Остановить API через Ctrl+C и запустить снова.
4. Выполнить GET по тому же `id`.
5. Сравнить значения до и после перезапуска.

Фактический результат, идентификатор созданной записи и скриншоты Swagger/SQL добавляются после локального выполнения. До выполнения этого сценария сохранение после перезапуска не считается подтверждённым.

## Файлы работы
- `backend/Data/AppDbContext.cs`
- `backend/Models/`
- `backend/Controllers/CreditRiskRequestsController.cs`
- `backend/Program.cs`
- `backend/Migrations/` (создаётся командой EF Core)
- `db/schema.sql`
- `docs/reports/lab-10.md`
