INSERT INTO roles (code) VALUES ('Customer'), ('Admin');
INSERT INTO statuses (code) VALUES ('New'), ('InProgress'), ('Closed'), ('Cancelled');
INSERT INTO systems (name) VALUES ('1С'), ('Jira');

INSERT INTO users (full_name, login, password_hash, role_id) VALUES
('Иванов Иван', 'employee', '"AQAAAAIAAYagAAAAEPB1dzNQAhG31PjSm8wXIOLnrad5xMiMznX4xekVqb5/gNOduUVxfsaOP04yB2rNEA=="', 1),
('Петров Пётр', 'admin', '"AQAAAAIAAYagAAAAEALR1tsSNH9zS308H23l/Nl1ltB1Y1Iq4p8QXEG4kCu/JzB9DJO0cBuGT2j5gPDgbg=="', 2);

INSERT INTO requests (number, title, description, system_id, status_id, customer_id, executor_id) VALUES
('A-101', 'Доступ к 1С', 'Нужен доступ для работы с отчётностью', 1, 1, 1, NULL),
('A-102', 'Доступ к Jira', 'Для ведения задач проекта', 2, 2, 1, 2),
('A-103', 'Доступ к 1С', 'Расширение прав для отдела', 1, 3, 1, 2),
('A-104', 'Доступ к Jira', 'Временный доступ на проект', 2, 4, 1, 2);