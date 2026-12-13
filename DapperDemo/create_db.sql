CREATE TABLE table_accounts(
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    login TEXT NOT NULL UNIQUE CHECK (login != ''),
    password TEXT NOT NULL,
    is_active INTEGER NOT NULL DEFAULT 1
);

CREATE table table_users(
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL CHECK (name != ''),
    phone TEXT NOT NULL CHECK (phone != ''),
    FOREIGN KEY (id) REFERENCES table_accounts(id) 
        ON UPDATE NO ACTION
        ON DELETE NO ACTION 
);

CREATE VIEW view_users AS
    SELECT table_users.id AS id,
           table_accounts.login AS login,
           table_users.name AS name, 
           table_users.phone AS phone            
    FROM table_users
        JOIN table_accounts 
            ON table_users.id = table_accounts.id;

INSERT INTO table_accounts(login, password) 
VALUES ('admin', 'admin'),
       ('user', 'user');

INSERT INTO table_users(name, phone) 
VALUES ('admin', '123'),
       ('user', '456');