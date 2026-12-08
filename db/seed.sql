-- Учебные пользователи.
INSERT INTO users (id, name, login) VALUES
    (1, 'Алексей Смирнов', 'asmirnov'),
    (2, 'Мария Иванова', 'mivanova')
ON CONFLICT (id) DO NOTHING;

-- Учебный справочник кредитных продуктов.
INSERT INTO credit_products (id, name) VALUES
    (1, 'Потребительский кредит'),
    (2, 'Автокредит')
ON CONFLICT (id) DO NOTHING;

-- Заявки показывают все четыре допустимых статуса.
INSERT INTO credit_risk_requests
    (id, number, title, description, credit_product_id, status,
     created_at, created_by_user_id, assignee_id)
VALUES
    (1, 'CR-2026-001', 'Потребительский кредит', 'Проверка платёжеспособности клиента', 1, 'New',
     '2026-12-01 09:00:00+03', 1, NULL),
    (2, 'CR-2026-002', 'Анализ автокредита', 'Проверка доходов и кредитной истории', 2, 'InProgress',
     '2026-12-02 10:30:00+03', 2, 1),
    (3, 'CR-2026-003', 'Повторная оценка клиента', 'Повторная проверка кредитной нагрузки', 1, 'Closed',
     '2026-12-03 12:15:00+03', 1, 2),
    (4, 'CR-2026-004', 'Заявка на автокредит', 'Клиент отказался продолжать оформление', 2, 'Cancelled',
     '2026-12-04 15:45:00+03', 2, NULL)
ON CONFLICT (id) DO NOTHING;

-- Синхронизация счётчиков identity после вставки фиксированных id.
SELECT setval(
    pg_get_serial_sequence('users', 'id'),
    GREATEST((SELECT COALESCE(MAX(id), 1) FROM users), 1),
    true
);

SELECT setval(
    pg_get_serial_sequence('credit_products', 'id'),
    GREATEST((SELECT COALESCE(MAX(id), 1) FROM credit_products), 1),
    true
);

SELECT setval(
    pg_get_serial_sequence('credit_risk_requests', 'id'),
    GREATEST((SELECT COALESCE(MAX(id), 1) FROM credit_risk_requests), 1),
    true
);
