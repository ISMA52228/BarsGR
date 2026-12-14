# BarsGR

Информационная система автоматизации анализа кредитных рисков в подсистеме управления кредитным портфелем АО «ТБанк».

**Студент:** Исмаил Тухватуллин · **Группа:** ТРИС-3-23

## Стек и версии

- Vue 3, Vue Router, Vite 6;
- Node.js 20+ и npm 10+;
- ASP.NET Core 8, Entity Framework Core 8.0.11;
- PostgreSQL 16+ (проверенная база Supabase использует PostgreSQL 17).

## Подготовка базы и локальных секретов

Для локальной установки создайте пустую базу PostgreSQL. Не запускайте `db/schema.sql` на существующей базе: учебный скрипт содержит `DROP TABLE`. Для приложения таблицы и начальные справочники создаются EF-миграциями.

Из каталога `backend` задайте строку подключения, ключ JWT длиной не менее 32 символов и пароли демонстрационных пользователей. Значения остаются в .NET User Secrets и не коммитятся:

```powershell
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=barsgr;Username=postgres;Password=<ваш-локальный-пароль>"
dotnet user-secrets set "Jwt:Key" "<случайный-секрет-не-короче-32-символов>"
dotnet user-secrets set "DemoAccounts:DispatcherPassword" "<локальный-пароль-диспетчера>"
dotnet user-secrets set "DemoAccounts:EngineerPassword" "<локальный-пароль-инженера>"
```

Если используется база Supabase, укажите её pooler host, порт, имя пользователя, SSL-параметры и пароль в `ConnectionStrings:Default`. Не вставляйте строку подключения в README, GitHub или frontend `.env`.

Установите EF CLI 8, если он ещё не установлен:

```powershell
dotnet tool install --global dotnet-ef --version 8.0.11
```

Примените миграции:

```powershell
cd backend
dotnet ef database update
```

При первом запуске сервер создаёт хэши паролей для двух demo-пользователей. Учётные данные задаются только локально через User Secrets.

## Запуск стенда

В первом терминале:

```powershell
cd backend
dotnet run --launch-profile http
```

API работает на `http://localhost:5000`, Swagger — на `http://localhost:5000/swagger`.

Во втором терминале:

```powershell
cd frontend
Copy-Item .env.example .env
npm ci
npm run dev
```

Vue работает на `http://localhost:5173`. В `.env.example` выставлен рабочий режим API:

```dotenv
VITE_API_BASE_URL=http://localhost:5000
VITE_USE_MOCK=false
```

Vite читает `.env` при старте. После изменения адреса API или режима перезапустите frontend. ASP.NET Core разрешает CORS для `http://localhost:5173` и `http://127.0.0.1:5173`.

## Сквозная проверка ЛР12

Пароли возьмите из User Secrets:

1. На `http://localhost:5173/login` войдите как `dispatcher`.
2. Создайте заявку через экран. После ответа UI покажет `id` и `number`.
3. На странице заявок назначьте аналитика `engineer`.
4. Выйдите, войдите как `engineer`, нажмите «Взять в работу».
5. Сверьте один и тот же `id` в UI и вкладке Network: POST создания должен вернуть 201, оба PATCH — 200.
6. Выполните SQL в pgAdmin или Supabase SQL Editor, подставив тот же id:

```sql
SELECT r.id, r.number, r.title, r.status, r.assignee_id
FROM public.credit_risk_requests AS r
WHERE r.id = <id_из_UI>;
```

Ожидаемая запись имеет тот же `number`, `assignee_id` инженера и статус `InProgress`. Перезапустите API и обновите список: запись должна остаться в PostgreSQL.

Таблица трёх критериев ЛР1, результаты API/SQL-повтора и шаги проверки — в [`docs/acceptance-check.md`](docs/acceptance-check.md). Предзащитный чек-лист и план семиминутного демо — в [`docs/predefense-check.md`](docs/predefense-check.md); черновик пояснительной записки — в [`docs/kursovaya-zapiska.md`](docs/kursovaya-zapiska.md); отчёт — в [`docs/reports/lab-13.md`](docs/reports/lab-13.md). Известные дефекты — в [`docs/known-defects.md`](docs/known-defects.md).

## Роли и демо-пользователи

- `dispatcher` — кредитный менеджер: создаёт заявки и назначает аналитика;
- `engineer` — кредитный аналитик: видит только назначенные заявки и меняет их статус.

Пароли в репозитории не хранятся. Сервер проверяет роль и назначение независимо от интерфейса.

## Данные и безопасность

Таблицы приложения: `users`, `credit_products`, `credit_risk_requests`. Миграции находятся в `backend/Migrations`. `db/schema.sql`, `db/seed.sql` и `db/queries.sql` — отдельные учебные SQL-примеры, не команды для существующей базы приложения.

В Supabase включён RLS на таблицах публичной схемы и закрыт прямой доступ ролям `anon`/ `authenticated`; приложение использует серверную PostgreSQL-роль через ASP.NET API. Не публикуйте JWT, пароль БД, User Secrets, `.env`, дампы, `node_modules`, `bin` или `obj`.

## Ограничения учебного стенда

- вход реализован учебным JWT со сроком действия 2 часа;
- демонстрационные пользователи создаются при заданных User Secrets;
- production-деплой, HTTPS и автоматическое обновление токенов не входят в эту лабораторную.


