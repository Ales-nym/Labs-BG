-- Учебное пересоздание: удаляем только свои таблицы
DROP TABLE IF EXISTS requests CASCADE;
DROP TABLE IF EXISTS users CASCADE;
DROP TABLE IF EXISTS systems CASCADE;

CREATE TABLE systems (
    id SERIAL PRIMARY KEY,
    name TEXT NOT NULL
);

CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    full_name TEXT NOT NULL,
    role TEXT NOT NULL CHECK (role IN ('Customer', 'Admin'))
);

CREATE TABLE requests (
    id SERIAL PRIMARY KEY,
    number TEXT NOT NULL UNIQUE,
    title TEXT NOT NULL,
    description TEXT NOT NULL,
    system_id INTEGER NOT NULL REFERENCES systems(id),
    status TEXT NOT NULL CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    created_at TIMESTAMP NOT NULL DEFAULT NOW(),
    customer_id INTEGER NOT NULL REFERENCES users(id),
    executor_id INTEGER NULL REFERENCES users(id)
);

-- Ускоряет фильтр по статусу
CREATE INDEX requests_status_idx ON requests (status);

-- Ускоряет фильтр/джойн по справочнику
CREATE INDEX requests_system_id_idx ON requests (system_id);