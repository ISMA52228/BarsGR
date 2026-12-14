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
- ASP.NET Core 8
- Entity Framework Core 8
- PostgreSQL
- JWT Bearer authentication

## Запуск клиентской части

Из папки `frontend` выполните:

```powershell
npm.cmd install
npm.cmd run dev
```

Создайте `.env` на основе `.env.example` и задайте адрес API:

```dotenv
VITE_API_BASE_URL=http://localhost:5000
VITE_USE_MOCK=false
```

## Запуск серверной части

Требуется .NET SDK 8. Из папки `backend`:

```powershell
dotnet restore
dotnet run
```

API: http://localhost:5000. Swagger: http://localhost:5000/swagger.

## PostgreSQL и EF Core

Строка подключения хранится только в User Secrets:

```powershell
cd backend
dotnet user-secrets set "ConnectionStrings:Default" "Host=ВАШ_HOST;Port=5432;Database=postgres;Username=ВАШ_USER;Password=ВАШ_ПАРОЛЬ;SSL Mode=Require"
```

Миграции применяются командами:

```powershell
dotnet ef migrations list
dotnet ef database update
```

Не запускайте `db/schema.sql` на существующей базе приложения: скрипт содержит DROP TABLE. Файлы `db/schema.sql` и `db/seed.sql` предназначены для отдельной учебной базы.

## ЛР11. Авторизация и разграничение доступа

Вход реализован через JWT Bearer. Сервер проверяет подпись, срок действия токена, роль пользователя и принадлежность заявки. Пароли обрабатываются `PasswordHasher<User>` из ASP.NET Identity; открытый пароль не сохраняется в PostgreSQL.

Перед первым запуском после применения новой миграции задайте локальные параметры:

```powershell
dotnet user-secrets set "Jwt:Key" "BarsGR-Lab11-Signing-Key-Replace-With-Long-Random-Value-2026"
dotnet user-secrets set "DemoAccounts:DispatcherPassword" "Passw0rd!"
dotnet user-secrets set "DemoAccounts:EngineerPassword" "Passw0rd!"
```

Это учебные пароли только для локального контура. Не используйте их в других системах и не добавляйте секреты в Git.

Учебные учётные записи:
- `dispatcher` — кредитный менеджер; создаёт заявки и назначает аналитиков.
- `engineer` — кредитный аналитик; меняет статус только назначенных ему заявок.

При старте приложения хэши паролей генерируются PasswordHasher и сохраняются в таблице `users`. Если настройки DemoAccounts не заданы, вход учебных пользователей не выполняется.

### Матрица доступа

- Гость: защищённые запросы возвращают 401.
- Кредитный менеджер: просмотр, создание заявок и назначение аналитика.
- Кредитный аналитик: просмотр только назначенных ему заявок и смена их статуса.
- Руководитель кредитного подразделения: просмотр всех заявок.

### Проверка API

1. `POST /api/v1/auth/login` — получить JWT.
2. В Swagger нажать Authorize и ввести токен.
3. Проверить `POST /api/v1/credit-risk-requests` без токена: 401.
4. Проверить создание от имени инженера: 403.
5. Проверить смену статуса чужой заявки от имени инженера: 403.
6. Назначить заявку инженеру от имени диспетчера и проверить успешную смену статуса этим инженером.

Не публикуйте токены, пароли, строки подключения и файлы User Secrets.
