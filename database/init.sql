DROP SCHEMA public CASCADE;
CREATE SCHEMA public;
GRANT ALL ON SCHEMA public TO public;

CREATE TABLE Users
(
    user_id    UUID PRIMARY KEY DEFAULT uuidv4(),
    username   TEXT UNIQUE NOT NULL,
    password   TEXT        NOT NULL,
    first_name TEXT        NULL,
    last_name  TEXT        NULL,
    email      TEXT UNIQUE NULL
);

CREATE TABLE Products
(
    product_id UUID PRIMARY KEY DEFAULT uuidv4(),
    user_id    UUID REFERENCES Users (user_id),
    name       TEXT           NOT NULL,
    price      NUMERIC(19, 2) NOT NULL,

    UNIQUE (user_id, name)
);

CREATE TABLE Files
(
    file_id  UUID PRIMARY KEY DEFAULT uuidv4(),
    user_id  UUID REFERENCES Users (user_id),
    filename TEXT NOT NULL,
    filepath TEXT NOT NULL UNIQUE,

    UNIQUE  (user_id, filename),
);

CREATE TABLE ProductFile
(
    file_id    UUID REFERENCES Files (file_id),
    product_id UUID REFERENCES Products (product_id),
    PRIMARY KEY (file_id, product_id)
);

INSERT INTO Users (username, password, first_name, last_name, email)
VALUES ('ElPaco2006', '12345', NULL, NULL, 'paco@elpaco.dev'),
       ('admin', 'admin', NULL, NULL, NULL),
       ('JuanP', 'contraseña', 'Juan', 'Perez', NULL);

WITH u AS (SELECT user_id FROM Users WHERE username = 'ElPaco2006' LIMIT 1)
INSERT
INTO Products (name, price, user_id)
VALUES ('Jailbreak de Consola', 200, (SELECT user_id FROM u)),
       ('Limpieza de equipo', 100, (SELECT user_id FROM u)),
       ('Cambio de pasta termica', 150, (SELECT user_id FROM u));