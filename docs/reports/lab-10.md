# Отчёт по лабораторной работе 10

## Студент
Тухватуллин Исмиал

## Группа
ТРИС-3-23

## Тема
Подключение ASP.NET Core Web API к PostgreSQL с использованием Entity Framework Core.

## Цель работы
Подключить серверную часть информационной системы к PostgreSQL с помощью Entity Framework Core и обеспечить хранение кредитных заявок в базе данных.

## Реализация

В проект добавлены:
- PostgreSQL-провайдер Npgsql и пакет Entity Framework Core Design;
- контекст данных `AppDbContext`;
- модели `User`, `CreditProduct` и `CreditRiskRequest`;
- DTO для создания заявки, назначения аналитика и изменения статуса;
- контроллер `CreditRiskRequestsController`;
- миграция `InitialCreate`.

В `AppDbContext` настроены таблицы, первичные и внешние ключи, уникальные индексы, ограничения CHECK и начальные записи справочников. Для кредитных заявок настроены связи с кредитным продуктом, автором и назначенным аналитиком.

Строка подключения считывается из `ConnectionStrings:Default`. Пароль хранится локально в User Secrets и не включается в репозиторий.

## Реализованные API-методы

| Метод | Назначение |
|---|---|
| GET /api/v1/credit-risk-requests | Получение списка заявок |
| GET /api/v1/credit-risk-requests/{id} | Получение заявки по идентификатору |
| POST /api/v1/credit-risk-requests | Создание заявки |
| PATCH /api/v1/credit-risk-requests/{id}/assignee | Назначение аналитика |
| PATCH /api/v1/credit-risk-requests/{id}/status | Изменение статуса |

Удаление заявок через API не предусмотрено. При недопустимом переходе между статусами сервер возвращает конфликт с кодом 409.

## Миграция базы данных

Миграция `InitialCreate` создана средствами EF Core. В каталоге `backend/Migrations` находятся три файла:
- `20261212165548_InitialCreate.cs`;
- `20261212165548_InitialCreate.Designer.cs`;
- `AppDbContextModelSnapshot.cs`.

Для проверки состояния миграций выполнена команда:

```powershell
dotnet ef migrations list
```

Сборка проекта завершилась успешно, в списке обнаружена миграция `InitialCreate`.

Затем выполнена команда:

```powershell
dotnet ef database update
```

Результат: `No migrations were applied. The database is already up to date.` Это означает, что новых неприменённых миграций не осталось.

## Проверка структуры и данных PostgreSQL

В Supabase Table Editor проверено наличие таблиц:
- `users`;
- `credit_products`;
- `credit_risk_requests`;
- `__EFMigrationsHistory`.

В таблице `credit_risk_requests` отображаются шесть записей. Среди них присутствует созданная для проверки заявка:

| Поле | Значение |
|---|---|
| id | 6 |
| number | CR-2026-4E6A4BF6 |
| title | Заявка на потребительский кредит |
| credit_product_id | 1 |
| status | InProgress |

Наличие записи в таблице PostgreSQL подтверждено через Supabase Table Editor. Получение списка заявок и отдельной заявки по идентификатору также проверялось через Swagger: запросы GET возвращали ответ 200 OK.

## Вывод

В ходе лабораторной работы серверная часть ASP.NET Core Web API подключена к PostgreSQL через Entity Framework Core. Создана и применена миграция `InitialCreate`, в базе данных присутствуют таблицы пользователей, кредитных продуктов и кредитных заявок. Реализованы методы получения, создания и изменения заявок. Проверка через Swagger и просмотр данных в Supabase подтвердили работу API с сохранёнными записями.

## Файлы проекта

- `backend/Data/AppDbContext.cs`;
- `backend/Models/`;
- `backend/Controllers/CreditRiskRequestsController.cs`;
- `backend/Program.cs`;
- `backend/Migrations/`;
- `db/schema.sql`;
- `docs/reports/lab-10.md`.
