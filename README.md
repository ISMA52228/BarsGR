# BarsGR

## Студент

Исмаил Тухватуллин

## Группа

ТРИС-3-23

## Тема

Информационная система автоматизации анализа кредитных рисков в подсистеме управления кредитным портфелем АО «ТБанк».

## Стек

- Vue 3
- Vue Router
- Vite
- ASP.NET Core
- PostgreSQL

## Запуск клиентской части

Требуется установленный Node.js LTS.

Из корневой папки проекта выполните:

```bash
cd frontend
npm install
```

Создайте файл `.env` на основе `.env.example` и укажите адрес:

```dotenv
VITE_API_BASE_URL=http://localhost:5000
```

Затем запустите клиент:

```bash
npm run dev
```

Откройте адрес, который покажет Vite. По умолчанию это http://localhost:5173.

Основные страницы:

- `/` — список кредитных заявок;
- `/new` — создание заявки;
- `/login` — вход в систему.

## Работа с данными

Клиент обращается к функциям `getTickets()` и `createTicket()` из `frontend/src/api/tickets.js`. Для учебной работы включён mock-режим. Переключатель `USE_MOCK` находится в этом же файле.

Mock имитирует ответы API и хранит демонстрационные заявки в памяти браузера. Для работы с реальным сервером установите `USE_MOCK = false` и запустите API по адресу из `.env`.

Файл `.env` не добавляется в Git. В репозитории хранится только `.env.example`.

## Запуск серверной части

Требуется установленный .NET SDK 8 или новее.

Из корневой папки проекта выполните:

```bash
cd backend
dotnet restore
dotnet run
```

API доступен по адресу http://localhost:5000.

- Swagger: http://localhost:5000/swagger
- Проверка доступности процесса: http://localhost:5000/health
- Информация о приложении: http://localhost:5000/info

`/health` проверяет только доступность запущенного процесса (liveness). Успешный ответ не означает, что создание кредитных заявок уже реализовано. Операции с заявками появятся в ЛР8.

На этапе ЛР7 серверный каркас ещё не сохраняет заявки в базе данных. Данные заявок в учебной версии пока находятся в памяти приложения и после перезапуска пропадают.


## Работа с PostgreSQL (ЛР9)

Для выполнения SQL-скриптов требуется установленный PostgreSQL и pgAdmin либо утилита `psql`.

Создайте отдельную учебную базу данных, например `barsgr_lab09`. Не используйте служебную базу `postgres` для выполнения лабораторной.

Через `psql` из корня репозитория:

```bash
createdb barsgr_lab09
psql -d barsgr_lab09 -f db/schema.sql
psql -d barsgr_lab09 -f db/seed.sql
psql -d barsgr_lab09 -f db/queries.sql
```

Через pgAdmin выполните файлы `db/schema.sql`, `db/seed.sql` и `db/queries.sql` по очереди в Query Tool учебной базы.

Файлы ЛР9:
- `db/schema.sql` — таблицы, ключи, ограничения и индексы;
- `db/seed.sql` — тестовые пользователи, кредитные продукты и заявки;
- `db/queries.sql` — фильтрация, сортировка, JOIN, GROUP BY и проверка CHECK;
- `docs/reports/lab-09.md` — отчёт по работе.

В Git не добавляйте пароль PostgreSQL, локальный файл конфигурации или дамп базы с персональными данными.


## ЛР10: PostgreSQL и Entity Framework Core

Серверная часть использует EF Core 8 и PostgreSQL через Npgsql. Перед запуском API настройте строку подключения локально:

```powershell
cd backend
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=barsgr_lab10;Username=postgres;Password=ВАШ_ПАРОЛЬ"
```

Создайте миграцию и примените её:

```powershell
dotnet restore
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Если `dotnet-ef` уже установлен, обновите его командой `dotnet tool update --global dotnet-ef --version 8.0.11`.

Запуск API:

```powershell
dotnet run
```

Маршруты заявок:
- `GET /api/v1/credit-risk-requests`
- `GET /api/v1/credit-risk-requests/{id}`
- `POST /api/v1/credit-risk-requests`
- `PATCH /api/v1/credit-risk-requests/{id}/assignee`
- `PATCH /api/v1/credit-risk-requests/{id}/status`

Удаление заявок не предусмотрено. Пароль задаётся через User Secrets и не хранится в репозитории. Каталог `backend/Migrations` создаётся командой EF Core и должен быть закоммичен.
