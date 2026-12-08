-- 1. Фильтр: показать новые заявки.
SELECT number, title, status, created_at
FROM credit_risk_requests
WHERE status = 'New';

-- 2. Сортировка: сначала самые свежие заявки.
SELECT number, title, status, created_at
FROM credit_risk_requests
ORDER BY created_at DESC;

-- 3. JOIN: показать название кредитного продукта,
-- а также имена создателя и назначенного аналитика.
SELECT
    r.number,
    r.title,
    p.name AS credit_product,
    creator.name AS created_by,
    assignee.name AS assignee,
    r.status
FROM credit_risk_requests AS r
JOIN credit_products AS p ON p.id = r.credit_product_id
JOIN users AS creator ON creator.id = r.created_by_user_id
LEFT JOIN users AS assignee ON assignee.id = r.assignee_id
ORDER BY r.created_at DESC;

-- 4. GROUP BY: количество заявок по каждому статусу.
SELECT status, COUNT(*) AS request_count
FROM credit_risk_requests
GROUP BY status
ORDER BY status;

-- 5. Проверка CHECK: PostgreSQL должен отклонить статус Done.
-- DO-блок перехватывает ожидаемую ошибку, поэтому скрипт можно выполнить целиком.
DO $$
BEGIN
    INSERT INTO credit_risk_requests
        (number, title, description, credit_product_id, status, created_by_user_id)
    VALUES
        ('CR-CHECK-TEST', 'Тест статуса', 'Проверка ограничения статуса', 1, 'Done', 1);

    RAISE EXCEPTION 'Ошибка проверки: статус Done был принят';
EXCEPTION
    WHEN check_violation THEN
        RAISE NOTICE 'Проверка пройдена: статус Done отклонён ограничением CHECK';
END;
$$;
