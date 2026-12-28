INSERT INTO systems (name) VALUES
('1С'), ('Jira');

INSERT INTO users (full_name, role) VALUES
('Иванов Иван', 'Customer'),
('Петров Пётр', 'Admin');

INSERT INTO requests (number, title, description, system_id, status, customer_id, executor_id) VALUES
('A-101', 'Доступ к 1С', 'Нужен доступ для работы с отчётностью', 1, 'New', 1, NULL),
('A-102', 'Доступ к Jira', 'Для ведения задач проекта', 2, 'InProgress', 1, 2),
('A-103', 'Доступ к 1С', 'Расширение прав для отдела', 1, 'Closed', 1, 2),
('A-104', 'Доступ к Jira', 'Временный доступ на проект', 2, 'Cancelled', 1, 2);