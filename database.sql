-- Создаем базы и таблицы
DROP DATABASE school;
CREATE DATABASE school;

\c school;

-- Таблица групп
CREATE TABLE "Groups" (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL
);

-- Таблица пользователей
CREATE TABLE "Users" (
    id SERIAL PRIMARY KEY,
    username VARCHAR(50) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    role VARCHAR(20) NOT NULL, -- "Student" или "Teacher"
    group_id INT REFERENCES "Groups"(id)
);

-- Таблица предметов
CREATE TABLE "Subjects" (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    group_id INT REFERENCES "Groups"(id),
    last_control_date DATE
);

-- Таблица оценок
CREATE TABLE "Grades" (
    id SERIAL PRIMARY KEY,
    student_id INT REFERENCES "Users"(id),
    subject_id INT REFERENCES "Subjects"(id),
    score100 INT NOT NULL,
    date DATE NOT NULL
);

