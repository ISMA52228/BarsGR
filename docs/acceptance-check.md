# Лист приёмки сквозного сценария ЛР12–13

Сценарий: Vue (5173) → ASP.NET Core API (5000) → PostgreSQL. Пароли брать из локального .NET User Secrets, не из репозитория.

| Критерий ЛР1 | Действие в интерфейсе | Network/API | PostgreSQL |
|---|---|---|---|
| 1. Создать кредитную заявку | `dispatcher` создаёт заявку, UI должен показать `id` и `number` | `POST /api/v1/credit-risk-requests` → 201 | Строка с теми же `id` и `number` |
| 2. Назначить аналитика | Менеджер выбирает `engineer` и нажимает «Назначить» | `PATCH /api/v1/credit-risk-requests/{id}/assignee` → 200 | `assignee_id` соответствует пользователю `engineer` |
| 3. Перевести заявку в работу | Войти как `engineer`, нажать «Взять в работу» | `PATCH /api/v1/credit-risk-requests/{id}/status` со статусом `InProgress` → 200 | Статус — `InProgress` |

## Последовательность для повторного прогона

1. Запустить PostgreSQL, API и frontend по README, выставить `VITE_USE_MOCK=false`.
2. Войти как `dispatcher`, создать заявку и записать `id`/`number`.
3. Назначить `engineer`; зафиксировать ответ PATCH в DevTools → Network.
4. Выйти, войти как `engineer`, перевести ту же заявку в работу.
5. Выполнить SQL ниже с тем же ID.
6. Перезапустить только API, обновить список и проверить сохранность.

```sql
SELECT r.id, r.number, r.title, r.status, r.assignee_id, u.login AS assignee_login
FROM public.credit_risk_requests AS r
LEFT JOIN public.users AS u ON u.id = r.assignee_id
WHERE r.id = <id_из_UI>;
```

## Фактический прогон API + PostgreSQL после исправления

Дата: 14.12.2026. ID `13`, номер `CR-2026-4B091377`.

| Критерий / проверка | Факт |
|---|---|
| Создать | POST → 201; id 13, номер `CR-2026-4B091377` |
| Назначить | PATCH → 200; `assignee_id=2`, `login=engineer` |
| В работу | PATCH → 200; `status=InProgress` |
| Рестарт API | GET после перезапуска вернул тот же id, номер, assignee и статус |
| SQL | Вернул `13 / CR-2026-4B091377 / InProgress / 2 / engineer` |
| Неавторизованный POST | 401 |
| Чтение чужой заявки аналитиком | 403 |
| Некорректная тема | 400 |
| Неизвестный id | 404 |
| Недопустимый переход статуса | 409 |

Запросы API выполнялись HTTP-клиентом, а не в браузерном DevTools. Экран `/login` открыт; полный пользовательский сценарий через UI и его скриншоты ещё следует повторить перед очной защитой. Подробности и план репетиции — [`docs/predefense-check.md`](predefense-check.md); отчёт — [`docs/reports/lab-13.md`](reports/lab-13.md).

