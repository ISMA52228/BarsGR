# Лист приёмки сквозного сценария ЛР12

Сценарий проверяется на одном PostgreSQL: Vue (5173) → ASP.NET Core API (5000) → PostgreSQL. Пароли брать из локального .NET User Secrets, не из репозитория.

| Критерий ЛР1 | Действие в интерфейсе | Network | PostgreSQL |
|---|---|---|---|
| 1. Создать кредитную заявку | `dispatcher` создаёт заявку, UI показывает её `id` и `number` | `POST /api/v1/credit-risk-requests` → 201; сохранить `id` ответа | Запрос по `id` возвращает ту же заявку |
| 2. Назначить аналитика | Менеджер выбирает `engineer` и нажимает «Назначить» | `PATCH /api/v1/credit-risk-requests/{id}/assignee` с `assigneeId` → 200 | `assignee_id` соответствует пользователю `engineer` |
| 3. Перевести заявку в работу | Выйти, войти как `engineer`, нажать «Взять в работу» | `PATCH /api/v1/credit-risk-requests/{id}/status` со статусом `InProgress` → 200 | Статус строки — `InProgress` |

## Последовательность

1. Запустить базу, API и frontend по README. Убедиться, что `VITE_USE_MOCK=false`.
2. Войти как `dispatcher`, создать заявку и записать отображённые `id` и `number`.
3. Назначить `engineer`. Проверить ответ PATCH в DevTools → Network.
4. Выйти, войти как `engineer`, нажать «Взять в работу» и проверить статус ответа.
5. Выполнить SQL ниже, подставив числовой `id` из UI. Сопоставить и `id`, и `number`.
6. Перезапустить только API, обновить список и проверить, что та же заявка сохранилась.

```sql
SELECT r.id, r.number, r.title, r.status, r.assignee_id, u.login AS assignee_login
FROM public.credit_risk_requests AS r
LEFT JOIN public.users AS u ON u.id = r.assignee_id
WHERE r.id = <id_из_UI>;
```

## Ожидаемый итог

В UI, ответах API и SQL один и тот же `id` и `number`; после двух PATCH исполнитель — `engineer`, статус — `InProgress`. После перезапуска API строка остаётся в PostgreSQL.

## Результат запуска

Проверки окружения и реальный сквозной прогон заносятся в `docs/reports/lab-12.md`. Не отмечать сценарий выполненным без наблюдаемого результата и фактического id.

