-- =====================================================================
--  Демонстрационный экзамен 09.02.07, Вариант № 3
--  Модуль № 1. Разработка базы данных средствами СУБД
--  ООО «СтройМатериалы» — магазин строительных материалов
--
--  СУБД: MS SQL Server 2022 (T-SQL)
--  Схема нормализована до 3НФ, обеспечена ссылочная целостность
--  (первичные и внешние ключи).
-- =====================================================================

USE master;
GO

IF DB_ID('stroymaterialy') IS NOT NULL
BEGIN
    ALTER DATABASE stroymaterialy SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE stroymaterialy;
END
GO

CREATE DATABASE stroymaterialy;
GO

USE stroymaterialy;
GO

-- ---------------------------------------------------------------------
--  Справочники
-- ---------------------------------------------------------------------

-- Роли пользователей
CREATE TABLE role (
    id    INT IDENTITY(1,1) PRIMARY KEY,
    name  NVARCHAR(50) NOT NULL UNIQUE
);
GO

-- Категории товаров
CREATE TABLE category (
    id    INT IDENTITY(1,1) PRIMARY KEY,
    name  NVARCHAR(100) NOT NULL UNIQUE
);
GO

-- Производители
CREATE TABLE manufacturer (
    id    INT IDENTITY(1,1) PRIMARY KEY,
    name  NVARCHAR(100) NOT NULL UNIQUE
);
GO

-- Поставщики
CREATE TABLE supplier (
    id    INT IDENTITY(1,1) PRIMARY KEY,
    name  NVARCHAR(100) NOT NULL UNIQUE
);
GO

-- Единицы измерения
CREATE TABLE unit (
    id    INT IDENTITY(1,1) PRIMARY KEY,
    name  NVARCHAR(20) NOT NULL UNIQUE
);
GO

-- Статусы заказа
CREATE TABLE order_status (
    id    INT IDENTITY(1,1) PRIMARY KEY,
    name  NVARCHAR(50) NOT NULL UNIQUE
);
GO

-- Пункты выдачи
CREATE TABLE pickup_point (
    id       INT IDENTITY(1,1) PRIMARY KEY,
    address  NVARCHAR(200) NOT NULL
);
GO

-- ---------------------------------------------------------------------
--  Пользователи
-- ---------------------------------------------------------------------
CREATE TABLE app_user (
    id          INT IDENTITY(1,1) PRIMARY KEY,
    role_id     INT NOT NULL,
    full_name   NVARCHAR(150) NOT NULL,
    login       NVARCHAR(100) NOT NULL UNIQUE,
    password    NVARCHAR(100) NOT NULL,
    CONSTRAINT fk_user_role FOREIGN KEY (role_id) REFERENCES role(id)
);
GO

-- ---------------------------------------------------------------------
--  Товары
-- ---------------------------------------------------------------------
CREATE TABLE product (
    article         NVARCHAR(20) PRIMARY KEY,
    name            NVARCHAR(150) NOT NULL,
    description     NVARCHAR(500),
    category_id     INT NOT NULL,
    manufacturer_id INT NOT NULL,
    supplier_id     INT NOT NULL,
    unit_id         INT NOT NULL,
    price           DECIMAL(10,2) NOT NULL CHECK (price >= 0),
    discount        INT NOT NULL DEFAULT 0 CHECK (discount >= 0 AND discount <= 100),
    stock_quantity  INT NOT NULL DEFAULT 0 CHECK (stock_quantity >= 0),
    photo           NVARCHAR(100),
    CONSTRAINT fk_product_category     FOREIGN KEY (category_id)     REFERENCES category(id),
    CONSTRAINT fk_product_manufacturer FOREIGN KEY (manufacturer_id) REFERENCES manufacturer(id),
    CONSTRAINT fk_product_supplier     FOREIGN KEY (supplier_id)     REFERENCES supplier(id),
    CONSTRAINT fk_product_unit         FOREIGN KEY (unit_id)         REFERENCES unit(id)
);
GO

-- ---------------------------------------------------------------------
--  Заказы
-- ---------------------------------------------------------------------
CREATE TABLE customer_order (
    id              INT IDENTITY(1,1) PRIMARY KEY,
    order_date      DATE NOT NULL,
    delivery_date   DATE,
    pickup_point_id INT NOT NULL,
    client_id       INT NOT NULL,
    receive_code    NVARCHAR(20),
    status_id       INT NOT NULL,
    CONSTRAINT fk_order_pickup FOREIGN KEY (pickup_point_id) REFERENCES pickup_point(id),
    CONSTRAINT fk_order_client FOREIGN KEY (client_id)       REFERENCES app_user(id),
    CONSTRAINT fk_order_status FOREIGN KEY (status_id)       REFERENCES order_status(id)
);
GO

-- Состав заказа (позиции). Связь «многие-ко-многим» заказ <-> товар.
CREATE TABLE order_item (
    id              INT IDENTITY(1,1) PRIMARY KEY,
    order_id        INT NOT NULL,
    product_article NVARCHAR(20) NOT NULL,
    quantity        INT NOT NULL CHECK (quantity > 0),
    CONSTRAINT fk_item_order   FOREIGN KEY (order_id)        REFERENCES customer_order(id) ON DELETE CASCADE,
    CONSTRAINT fk_item_product FOREIGN KEY (product_article) REFERENCES product(article),
    CONSTRAINT uq_order_product UNIQUE (order_id, product_article)
);
GO

-- =====================================================================
--  Наполнение справочников
-- =====================================================================

SET IDENTITY_INSERT role ON;
INSERT INTO role (id, name) VALUES
    (1, N'Администратор'),
    (2, N'Менеджер'),
    (3, N'Авторизированный клиент');
SET IDENTITY_INSERT role OFF;
GO

SET IDENTITY_INSERT category ON;
INSERT INTO category (id, name) VALUES
    (1, N'Общестроительные материалы'),
    (2, N'Стеновые и фасадные материалы'),
    (3, N'Сухие строительные смеси и гидроизоляция'),
    (4, N'Ручной инструмент'),
    (5, N'Защита лица, глаз, головы');
SET IDENTITY_INSERT category OFF;
GO

SET IDENTITY_INSERT manufacturer ON;
INSERT INTO manufacturer (id, name) VALUES
    (1,  N'М500'),
    (2,  N'Изостронг'),
    (3,  N'Knauf'),
    (4,  N'MixMaster'),
    (5,  N'ЛСР'),
    (6,  N'ВОЛМА'),
    (7,  N'Vinylon'),
    (8,  N'Павловский завод'),
    (9,  N'Weber'),
    (10, N'Hesler'),
    (11, N'Armero'),
    (12, N'Wenzo Roma'),
    (13, N'KILIMGRIN'),
    (14, N'Исток'),
    (15, N'RUIZ'),
    (16, N'Husqvarna'),
    (17, N'Delta');
SET IDENTITY_INSERT manufacturer OFF;
GO

SET IDENTITY_INSERT supplier ON;
INSERT INTO supplier (id, name) VALUES
    (1,  N'М500'),
    (2,  N'Изостронг'),
    (3,  N'Knauf'),
    (4,  N'MixMaster'),
    (5,  N'ЛСР'),
    (6,  N'ВОЛМА'),
    (7,  N'Vinylon'),
    (8,  N'Павловский завод'),
    (9,  N'Weber'),
    (10, N'Hesler'),
    (11, N'Armero'),
    (12, N'Wenzo Roma'),
    (13, N'KILIMGRIN'),
    (14, N'Исток'),
    (15, N'RUIZ'),
    (16, N'Husqvarna'),
    (17, N'Delta');
SET IDENTITY_INSERT supplier OFF;
GO

SET IDENTITY_INSERT unit ON;
INSERT INTO unit (id, name) VALUES
    (1, N'шт.');
SET IDENTITY_INSERT unit OFF;
GO

SET IDENTITY_INSERT order_status ON;
INSERT INTO order_status (id, name) VALUES
    (1, N'Новый'),
    (2, N'В обработке'),
    (3, N'Завершен'),
    (4, N'Отменен');
SET IDENTITY_INSERT order_status OFF;
GO

SET IDENTITY_INSERT pickup_point ON;
INSERT INTO pickup_point (id, address) VALUES
    (1,  N'420151, г. Лесной, ул. Вишневая, 32'),
    (2,  N'125061, г. Лесной, ул. Подгорная, 8'),
    (3,  N'630370, г. Лесной, ул. Шоссейная, 24'),
    (4,  N'400562, г. Лесной, ул. Зеленая, 32'),
    (5,  N'614510, г. Лесной, ул. Маяковского, 47'),
    (6,  N'410542, г. Лесной, ул. Светлая, 46'),
    (7,  N'620839, г. Лесной, ул. Цветочная, 8'),
    (8,  N'443890, г. Лесной, ул. Коммунистическая, 1'),
    (9,  N'603379, г. Лесной, ул. Спортивная, 46'),
    (10, N'603721, г. Лесной, ул. Гоголя, 41'),
    (11, N'410172, г. Лесной, ул. Северная, 13'),
    (12, N'614611, г. Лесной, ул. Молодежная, 50'),
    (13, N'454311, г. Лесной, ул. Новая, 19'),
    (14, N'660007, г. Лесной, ул. Октябрьская, 19'),
    (15, N'603036, г. Лесной, ул. Садовая, 4'),
    (16, N'394060, г. Лесной, ул. Фрунзе, 43'),
    (17, N'410661, г. Лесной, ул. Школьная, 50'),
    (18, N'625590, г. Лесной, ул. Коммунистическая, 20'),
    (19, N'625683, г. Лесной, ул. 8 Марта'),
    (20, N'450983, г. Лесной, ул. Комсомольская, 26'),
    (21, N'394782, г. Лесной, ул. Чехова, 3'),
    (22, N'603002, г. Лесной, ул. Дзержинского, 28'),
    (23, N'450558, г. Лесной, ул. Набережная, 30'),
    (24, N'344288, г. Лесной, ул. Чехова, 1'),
    (25, N'614164, г. Лесной, ул. Степная, 30'),
    (26, N'394242, г. Лесной, ул. Коммунистическая, 43'),
    (27, N'660540, г. Лесной, ул. Солнечная, 25'),
    (28, N'125837, г. Лесной, ул. Шоссейная, 40'),
    (29, N'125703, г. Лесной, ул. Партизанская, 49'),
    (30, N'625283, г. Лесной, ул. Победы, 46'),
    (31, N'614753, г. Лесной, ул. Полевая, 35'),
    (32, N'426030, г. Лесной, ул. Маяковского, 44'),
    (33, N'450375, г. Лесной, ул. Клубная, 44'),
    (34, N'625560, г. Лесной, ул. Некрасова, 12'),
    (35, N'630201, г. Лесной, ул. Комсомольская, 17'),
    (36, N'190949, г. Лесной, ул. Мичурина, 26');
SET IDENTITY_INSERT pickup_point OFF;
GO

-- =====================================================================
--  Пользователи
-- =====================================================================
SET IDENTITY_INSERT app_user ON;
INSERT INTO app_user (id, role_id, full_name, login, password) VALUES
    (1,  1, N'Ворсин Петр Евгеньевич',        N'94d5ous@gmail.com',     N'uzWC67'),
    (2,  1, N'Старикова Елена Павловна',       N'uth4iz@mail.com',       N'2L6KZG'),
    (3,  1, N'Одинцов Серафим Артёмович',      N'yzls62@outlook.com',    N'JlFRCZ'),
    (4,  2, N'Степанов Михаил Артёмович',      N'1diph5e@tutanota.com',  N'8ntwUp'),
    (5,  2, N'Ворсин Петр Евгеньевич',         N'tjde7c@yahoo.com',      N'YOyhfR'),
    (6,  2, N'Старикова Елена Павловна',       N'wpmrc3do@tutanota.com', N'RSbvHv'),
    (7,  3, N'Михайлюк Анна Вячеславовна',     N'5d4zbu@tutanota.com',   N'rwVDh9'),
    (8,  3, N'Ситдикова Елена Анатольевна',    N'ptec8ym@yahoo.com',     N'LdNyos'),
    (9,  3, N'Никифорова Весения Николаевна',  N'1qz4kw@mail.com',       N'gynQMT'),
    (10, 3, N'Сазонов Руслан Германович',      N'4np6se@mail.com',       N'AtnDjr');
SET IDENTITY_INSERT app_user OFF;
GO

-- =====================================================================
--  Товары (здесь нет IDENTITY_INSERT, так как первичный ключ - статья (NVARCHAR))
-- =====================================================================
INSERT INTO product
    (article, name, description, category_id, manufacturer_id, supplier_id, unit_id, price, discount, stock_quantity, photo)
VALUES
    (N'PMEZMH', N'Цемент',                                 N'Цемент Евроцемент М500 Д0 ЦЕМ I 42,5 50 кг',                                                                  1, 1,  1,  1, 440.00,  8,  34, N'PMEZMH.jpg'),
    (N'BPV4MM', N'Пленка техническая',                     N'Пленка техническая полиэтиленовая Изостронг 60 мк 3 м рукав 1,5 м, пог.м',                                     1, 2,  2,  1, 8.00,    8,  2,  N'BPV4MM.jpg'),
    (N'JVL42J', N'Пленка техническая',                     N'Пленка техническая полиэтиленовая Изостронг 100 мк 3 м рукав 1,5 м, пог.м',                                    1, 2,  2,  1, 13.00,   4,  34, N'JVL42J.jpg'),
    (N'F895RB', N'Песок строительный',                     N'Песок строительный 50 кг',                                                                                    1, 3,  3,  1, 102.00,  6,  7,  N'F895RB.jpg'),
    (N'3XBOTN', N'Керамзит фракция',                       N'Керамзит фракция 10-20 мм 0,05 куб.м',                                                                        1, 4,  4,  1, 110.00,  5,  21, N'3XBOTN.jpg'),
    (N'3L7RCZ', N'Газобетон',                              N'Газобетон ЛСР 100х250х625 мм D400',                                                                           2, 5,  5,  1, 7400.00, 2,  20, N'3L7RCZ.jpg'),
    (N'S72AM3', N'Пазогребневая плита',                    N'Пазогребневая плита ВОЛМА Гидро 667х500х80 мм полнотелая',                                                     2, 6,  6,  1, 500.00,  5,  35, N'S72AM3.jpg'),
    (N'2G3280', N'Угол наружный',                          N'Угол наружный Vinylon 3050 мм серо-голубой',                                                                  2, 7,  7,  1, 795.00,  9,  20, N'2G3280.jpg'),
    (N'MIO8YV', N'Кирпич',                                 N'Кирпич рядовой Боровичи полнотелый М150 250х120х65 мм 1NF',                                                    2, 6,  6,  1, 30.00,   9,  31, N'MIO8YV.jpg'),
    (N'UER2QD', N'Скоба для пазогребневой плиты',          N'Скоба для пазогребневой плиты Knauf С1 120х100 мм',                                                            2, 3,  3,  1, 25.00,   8,  27, N'UER2QD.jpg'),
    (N'ZR70B4', N'Кирпич',                                 N'Кирпич рядовой силикатный Павловский завод полнотелый М200 250х120х65 мм 1NF',                                2, 8,  8,  1, 16.00,   3,  0,  NULL),
    (N'LPDDM4', N'Штукатурка гипсовая',                    N'Штукатурка гипсовая Knauf Ротбанд 30 кг',                                                                     3, 3,  3,  1, 500.00,  6,  38, NULL),
    (N'LQ48MW', N'Штукатурка гипсовая',                    N'Штукатурка гипсовая Knauf МП-75 машинная 30 кг',                                                              3, 9,  9,  1, 462.00,  6,  33, NULL),
    (N'O43COU', N'Шпаклевка',                              N'Шпаклевка полимерная Weber.vetonit LR + для сухих помещений белая 20 кг',                                      3, 6,  6,  1, 750.00,  1,  16, NULL),
    (N'M26EXW', N'Клей для плитки, керамогранита и камня', N'Клей для плитки, керамогранита и камня Крепс Усиленный серый (класс С1) 25 кг',                                3, 3,  3,  1, 340.00,  8,  0,  NULL),
    (N'K0YACK', N'Смесь цементно-песчаная',                N'Смесь цементно-песчаная (ЦПС) 300 по ТУ MixMaster Универсал 25 кг',                                            3, 4,  4,  1, 160.00,  8,  19, NULL),
    (N'ASPXSG', N'Ровнитель',                              N'Ровнитель (наливной пол) финишный Weber.vetonit 4100 самовыравнивающийся высокопрочный 20 кг',                3, 9,  9,  1, 711.00,  10, 20, NULL),
    (N'ZKQ5FF', N'Лезвие для ножа',                        N'Лезвие для ножа Hesler 18 мм прямое (10 шт.)',                                                                 4, 10, 10, 1, 65.00,   6,  6,  NULL),
    (N'4WZEOT', N'Лезвие для ножа',                        N'Лезвие для ножа Armero 18 мм прямое (10 шт.)',                                                                 4, 11, 11, 1, 110.00,  6,  17, NULL),
    (N'4JR1HN', N'Шпатель',                                N'Шпатель малярный 100 мм с пластиковой ручкой',                                                                4, 10, 10, 1, 26.00,   6,  7,  NULL),
    (N'Z3XFSP', N'Нож строительный',                       N'Нож строительный Hesler 18 мм с ломающимся лезвием пластиковый корпус',                                        4, 10, 10, 1, 63.00,   8,  5,  NULL),
    (N'I6MH89', N'Валик',                                  N'Валик Wenzo Roma полиакрил 250 мм ворс 18 мм для красок грунтов и антисептиков на водной основе с рукояткой', 4, 12, 12, 1, 326.00,  12, 3,  NULL),
    (N'83M5ME', N'Кисть',                                  N'Кисть плоская смешанная щетина 100х12 мм для красок и антисептиков на водной основе',                          4, 11, 11, 1, 122.00,  9,  26, NULL),
    (N'61PGH3', N'Очки защитные',                          N'Очки защитные Delta Plus KILIMANDJARO (KILIMGRIN) открытые с прозрачными линзами',                             5, 13, 13, 1, 184.00,  6,  25, NULL),
    (N'GN6ICZ', N'Каска защитная',                         N'Каска защитная Исток (КАС001О) оранжевая',                                                                     5, 14, 14, 1, 154.00,  15, 8,  NULL),
    (N'Z3LO0U', N'Очки защитные',                          N'Очки защитные Delta Plus RUIZ (RUIZ1VI) закрытые с прозрачными линзами',                                       5, 15, 15, 1, 228.00,  9,  11, NULL),
    (N'QHNOKR', N'Маска защитная',                         N'Маска защитная Исток (ЩИТ001) ударопрочная и термостойкая',                                                    5, 14, 14, 1, 251.00,  2,  22, NULL),
    (N'EQ6RKO', N'Подшлемник',                             N'Подшлемник для каски одноразовый',                                                                            5, 16, 16, 1, 36.00,   17, 22, NULL),
    (N'81F1WG', N'Каска защитная',                         N'Каска защитная Delta Plus BASEBALL DIAMOND V UP (DIAM5UPBCFLBS) белая',                                        5, 17, 17, 1, 1500.00, 2,  13, NULL),
    (N'0YGHZ7', N'Очки защитные',                          N'Очки защитные Husqvarna Clear (5449638-01) открытые с прозрачными линзами',                                    5, 16, 16, 1, 700.00,  9,  36, NULL);
GO

-- =====================================================================
--  Заказы
-- =====================================================================
SET IDENTITY_INSERT customer_order ON;
INSERT INTO customer_order
    (id, order_date, delivery_date, pickup_point_id, client_id, receive_code, status_id)
VALUES
    (1,  '2025-02-27', '2025-04-20', 1,  7,  N'901', 3),
    (2,  '2024-09-28', '2025-04-21', 11, 8,  N'902', 3),
    (3,  '2025-03-21', '2025-04-22', 2,  9,  N'903', 3),
    (4,  '2025-02-20', '2025-04-23', 11, 10, N'904', 3),
    (5,  '2025-03-17', '2025-04-24', 2,  7,  N'905', 3),
    (6,  '2025-03-01', '2025-04-25', 15, 8,  N'906', 3),
    (7,  '2025-02-28', '2025-04-26', 3,  9,  N'907', 3),
    (8,  '2025-03-31', '2025-04-27', 19, 10, N'908', 1),
    (9,  '2025-04-02', '2025-04-28', 5,  9,  N'909', 1),
    (10, '2025-04-03', '2025-04-29', 19, 10, N'910', 1);
SET IDENTITY_INSERT customer_order OFF;
GO

-- Состав заказов
INSERT INTO order_item (order_id, product_article, quantity) VALUES
    (1,  N'PMEZMH', 2),
    (1,  N'BPV4MM', 2),
    (2,  N'JVL42J', 1),
    (2,  N'F895RB', 1),
    (3,  N'3XBOTN', 10),
    (3,  N'3L7RCZ', 10),
    (4,  N'S72AM3', 5),
    (4,  N'2G3280', 4),
    (5,  N'MIO8YV', 2),
    (5,  N'UER2QD', 2),
    (6,  N'ZR70B4', 1),
    (6,  N'LPDDM4', 1),
    (7,  N'LQ48MW', 10),
    (7,  N'O43COU', 10),
    (8,  N'M26EXW', 5),
    (8,  N'K0YACK', 4),
    (9,  N'ASPXSG', 5),
    (9,  N'ZKQ5FF', 1),
    (10, N'4WZEOT', 5),
    (10, N'4JR1HN', 5);
GO