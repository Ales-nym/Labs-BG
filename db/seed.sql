INSERT INTO roles (code) VALUES ('Admin'), ('Employee'), ('User');

INSERT INTO statuses (code) VALUES ('New'), ('InProgress'), ('Resolved'), ('Closed');

INSERT INTO systems (name) VALUES
('CRM-система'), ('Jira'), ('1С'), ('ServiceDesk'), ('Битрикс24'),
('Корпоративный портал'), ('БЦ'), ('Microsoft 365'), ('GitLab');

INSERT INTO users (full_name, login, password_hash, role_id) VALUES
('Куликова Алеся', 'admin', 'AQAAAAIAAYagAAAAEGNK7DkckYmLSpsROQdAOangatx9ivvCxKD6+U+AgAwa1vDBUrpwVIN8tJ/WqFnv2Q==', 1),
('Иванов Иван Иванович', 'IvanovII', 'AQAAAAIAAYagAAAAEPHJf5oS+MlGL6lQsr9slUb0JbVYg/TVJhiYaQsGKCHTwXWqvqc6Ah5JQgDr0cUC0g==', 2),
('Петров Петр Петрович', 'PetrovPP', 'AQAAAAIAAYagAAAAEFvhnkSQXYATzvZC41dLfA24cvT7VEQeYm6H8QhXfyBuOV955/LwSqCicuHOaEsn5A==', 2),
('NoName', 'UserUU', 'AQAAAAIAAYagAAAAELwqQPVxMlHNPKC0nAv9PL4wf7KeuBwnFayBC7KDZnYlL/+13EqoPgMHUx0HPd2g3Q==', 3),
('YesName', 'UserII', 'AQAAAAIAAYagAAAAEM2/aUMKg7QXg2OD/uv+isOaBuopFgkNudt+GwiqumrD4seFX1DqmjUwNdvJxeCZ6Q==', 3);

INSERT INTO requests (number, title, description, system_id, status_id, customer_id, executor_id) VALUES
('A-101', 'Доступ к 1С', 'Нужен доступ для работы с отчётностью', 3, 1, 4, NULL),
('A-102', 'Доступ к Jira', 'Для ведения задач проекта', 2, 2, 4, 2),
('A-103', 'Доступ к CRM', 'Расширение прав для отдела', 1, 3, 5, 3),
('A-104', 'Доступ к GitLab', 'Временный доступ на проект', 9, 4, 5, 2);