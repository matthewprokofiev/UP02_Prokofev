CREATE DATABASE MirIgrushek;
GO
USE MirIgrushek;
GO

CREATE TABLE Role (
    RoleID INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL
);

CREATE TABLE [User] (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    RoleID INT NOT NULL FOREIGN KEY REFERENCES Role(RoleID),
    FullName NVARCHAR(150) NOT NULL,
    Login NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL
);

CREATE TABLE Category (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL
);

CREATE TABLE Manufacturer (
    ManufacturerID INT IDENTITY(1,1) PRIMARY KEY,
    ManufacturerName NVARCHAR(100) NOT NULL
);

CREATE TABLE Supplier (
    SupplierID INT IDENTITY(1,1) PRIMARY KEY,
    SupplierName NVARCHAR(100) NOT NULL
);

CREATE TABLE Unit (
    UnitID INT IDENTITY(1,1) PRIMARY KEY,
    UnitName NVARCHAR(20) NOT NULL
);

CREATE TABLE Product (
    ProductID INT PRIMARY KEY,
    Article NVARCHAR(20) NOT NULL UNIQUE,
    ProductName NVARCHAR(300) NOT NULL,
    UnitID INT NOT NULL FOREIGN KEY REFERENCES Unit(UnitID),
    Price DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
    SupplierID INT NOT NULL FOREIGN KEY REFERENCES Supplier(SupplierID),
    ManufacturerID INT NOT NULL FOREIGN KEY REFERENCES Manufacturer(ManufacturerID),
    CategoryID INT NOT NULL FOREIGN KEY REFERENCES Category(CategoryID),
    Discount INT NOT NULL CHECK (Discount BETWEEN 0 AND 100),
    QuantityInStock INT NOT NULL CHECK (QuantityInStock >= 0),
    Description NVARCHAR(MAX) NULL,
    Photo NVARCHAR(100) NULL
);

CREATE TABLE PickupPoint (
    PickupPointID INT IDENTITY(1,1) PRIMARY KEY,
    Address NVARCHAR(200) NOT NULL
);

CREATE TABLE OrderStatus (
    OrderStatusID INT IDENTITY(1,1) PRIMARY KEY,
    OrderStatusName NVARCHAR(50) NOT NULL
);

CREATE TABLE [Order] (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    OrderDate DATE NOT NULL,
    DeliveryDate DATE NOT NULL,
    PickupPointID INT NOT NULL FOREIGN KEY REFERENCES PickupPoint(PickupPointID),
    UserID INT NOT NULL FOREIGN KEY REFERENCES [User](UserID),
    ReceiveCode INT NOT NULL,
    OrderStatusID INT NOT NULL FOREIGN KEY REFERENCES OrderStatus(OrderStatusID),
    CHECK (DeliveryDate >= OrderDate)
);

CREATE TABLE OrderProduct (
    OrderID INT NOT NULL FOREIGN KEY REFERENCES [Order](OrderID),
    ProductID INT NOT NULL FOREIGN KEY REFERENCES Product(ProductID),
    Quantity INT NOT NULL CHECK (Quantity > 0),
    PRIMARY KEY (OrderID, ProductID)
);
GO

INSERT INTO Role (RoleName) VALUES
(N'Администратор'),
(N'Менеджер'),
(N'Авторизированный клиент');

INSERT INTO [User] (RoleID, FullName, Login, Password) VALUES
(1, N'Ворсин Петр Евгеньевич', N'94d5ous@gmail.com', N'uzWC67'),
(1, N'Старикова Елена Павловна', N'uth4iz@mail.com', N'2L6KZG'),
(1, N'Одинцов Серафим Артёмович', N'yzls62@outlook.com', N'JlFRCZ'),
(2, N'Михайлюк Анна Вячеславовна', N'1diph5e@tutanota.com', N'8ntwUp'),
(2, N'Ситдикова Елена Анатольевна', N'tjde7c@yahoo.com', N'YOyhfR'),
(2, N'Никифорова Весения Николаевна', N'wpmrc3do@tutanota.com', N'RSbvHv'),
(3, N'Степанов Михаил Артёмович', N'5d4zbu@tutanota.com', N'rwVDh9'),
(3, N'Ворсин Петр Евгеньевич', N'ptec8ym@yahoo.com', N'LdNyos'),
(3, N'Старикова Елена Павловна', N'1qz4kw@mail.com', N'gynQMT'),
(3, N'Сазонов Руслан Германович', N'4np6se@mail.com', N'AtnDjr');

INSERT INTO Category (CategoryName) VALUES
(N'Игровой набор'),
(N'Конструктор'),
(N'Детский музыкальный инструмент'),
(N'Машинка');

INSERT INTO Manufacturer (ManufacturerName) VALUES
(N'ABSпластик'),
(N'BambiniFelici'),
(N'Junion');

INSERT INTO Supplier (SupplierName) VALUES
(N'Pikeshop'),
(N'Playbig'),
(N'Knauf'),
(N'CHILITOY'),
(N'Vinylon');

INSERT INTO Unit (UnitName) VALUES
(N'шт.');

INSERT INTO Product (ProductID, Article, ProductName, UnitID, Price, SupplierID, ManufacturerID, CategoryID, Discount, QuantityInStock, Description, Photo) VALUES
(1, N'PMEZMH', N'Детский игровой набор машинок Щенячий патруль / Dogs mini . 9 героев + 9 инерфионных машинок', 1, 1414, 1, 1, 1, 22, 50, N'Детский набор машинок с героями мультсериала «Щенячий патруль» подойдет как для мальчиков, так и для девочек. В детский набор входит 9 фигурок щенков спасателей.', N'1.jpg'),
(2, N'BPV4MM', N'Конструктор Гарри Поттер Сова Букля 630 деталей совместим с lego harry potter, лего совместимый)', 1, 771, 2, 1, 2, 15, 26, N'Коллекционная модель Букля состоит из множества потрясающих элементов, а также специального механизма внутри. С его помощью можно плавно поднимать-опускать крылья птицы.', N'2.jpg'),
(3, N'JVL42J', N'Музыкальные инструменты для детей, ксилофон, барабаны, развивающие игрушки, игрушки для детей', 1, 2750, 2, 2, 3, 15, 0, N'Откройте мир музыки для вашего ребенка с этой уникальной игрушкой! Это многофункциональное музыкальное чудо объединяет в себе всё, что нужно для творческого развития.', N'3.jpg'),
(4, N'F895RB', N'Машинка игрушка диско шар светящаяся музыкальная', 1, 368, 3, 1, 4, 6, 7, N'Светящаяся музыкальная машина с диско шаром переливается разными цветами, играет ритмичные мелодии, объезжает препятствия и крутится, поэтому с ней точно не будет скучно.', N'4.jpg'),
(5, N'3XBOTN', N'Игровой набор Hot Wheels Action Loop Cyclone Challenge Track, с машинкой и удобным хранением, HTK16', 1, 3426, 3, 2, 1, 10, 21, N'Игровой набор Hot Wheels Action Loop Cyclone Challenge Track - это уникальная игра, которая позволит вам испытать себя и своих друзей в скорости и ловкости. Этот набор состоит из металлической дорожки с циклоном, которая создает потрясающий эффект и добавляет дополнительную сложность в игру.', N'5.jpg'),
(6, N'3L7RCZ', N'Игровой набор с деревянными машинками Стройплощадка Кран-Паркс, Junion', 1, 7400, 3, 3, 1, 15, 0, N'Игровой набор «Стройплощадка Кран-Паркс Junion» — это большая игрушечная парковка с деревянными машинками и настоящим подъёмным краном, придуманная в Яндексе настоящими родителями.', N'6.jpg'),
(7, N'S72AM3', N'Синтезатор детский с микрофоном 61 клавиша', 1, 1749, 4, 3, 3, 10, 35, N'Откройте для ребенка дверь в мир музыки с детским синтезатором! Этот компактный инструмент с микрофоном станет верным другом для юных музыкантов, помогая им развивать творческий потенциал и получать удовольствие от игры.', N'7.jpg'),
(8, N'2G3280', N'Деревянный игровой набор JUNION Стройплощадка "Кран-Паркс" с подъёмным, строительным краном и машинками, 18 предметов, подвижные элементы', 1, 1624, 5, 3, 1, 9, 20, N'Игровой набор «Стройплощадка Кран-Паркс Junion» — это большая игрушечная парковка с деревянными машинками и настоящим подъёмным краном, придуманная в Яндексе настоящими родителями.', N'8.jpg'),
(9, N'MIO8YV', N'Музыкальная игрушка интерактивная Пульт, детский прорезыватель для малышей', 1, 305, 5, 2, 3, 9, 31, N'Музыкальная игрушка интерактивная Пульт, детский прорезыватель для малышей', N'9.jpg'),
(10, N'UER2QD', N'Большой набор опытов и экспериментов для детей 14 в 1', 1, 2506, 5, 2, 1, 8, 27, N'Большой набор опытов и экспериментов для детей 14 в 1', N'10.jpg');

INSERT INTO PickupPoint (Address) VALUES
(N'420151, г. Лесной, ул. Вишневая, 32'),
(N'125061, г. Лесной, ул. Подгорная, 8'),
(N'630370, г. Лесной, ул. Шоссейная, 24'),
(N'400562, г. Лесной, ул. Зеленая, 32'),
(N'614510, г. Лесной, ул. Маяковского, 47'),
(N'410542, г. Лесной, ул. Светлая, 46'),
(N'620839, г. Лесной, ул. Цветочная, 8'),
(N'443890, г. Лесной, ул. Коммунистическая, 1'),
(N'603379, г. Лесной, ул. Спортивная, 46'),
(N'603721, г. Лесной, ул. Гоголя, 41'),
(N'410172, г. Лесной, ул. Северная, 13'),
(N'614611, г. Лесной, ул. Молодежная, 50'),
(N'454311, г. Лесной, ул. Новая, 19'),
(N'660007, г. Лесной, ул. Октябрьская, 19'),
(N'603036, г. Лесной, ул. Садовая, 4'),
(N'394060, г. Лесной, ул. Фрунзе, 43'),
(N'410661, г. Лесной, ул. Школьная, 50'),
(N'625590, г. Лесной, ул. Коммунистическая, 20'),
(N'625683, г. Лесной, ул. 8 Марта'),
(N'450983, г. Лесной, ул. Комсомольская, 26'),
(N'394782, г. Лесной, ул. Чехова, 3'),
(N'603002, г. Лесной, ул. Дзержинского, 28'),
(N'450558, г. Лесной, ул. Набережная, 30'),
(N'344288, г. Лесной, ул. Чехова, 1'),
(N'614164, г. Лесной, ул. Степная, 30'),
(N'394242, г. Лесной, ул. Коммунистическая, 43'),
(N'660540, г. Лесной, ул. Солнечная, 25'),
(N'125837, г. Лесной, ул. Шоссейная, 40'),
(N'125703, г. Лесной, ул. Партизанская, 49'),
(N'625283, г. Лесной, ул. Победы, 46'),
(N'614753, г. Лесной, ул. Полевая, 35'),
(N'426030, г. Лесной, ул. Маяковского, 44'),
(N'450375, г. Лесной, ул. Клубная, 44'),
(N'625560, г. Лесной, ул. Некрасова, 12'),
(N'630201, г. Лесной, ул. Комсомольская, 17'),
(N'190949, г. Лесной, ул. Мичурина, 26');

INSERT INTO OrderStatus (OrderStatusName) VALUES
(N'Завершен'),
(N'Новый');

INSERT INTO [Order] (OrderDate, DeliveryDate, PickupPointID, UserID, ReceiveCode, OrderStatusID) VALUES
('2025-02-27', '2025-04-20', 1, 7, 901, 1),
('2024-09-28', '2025-04-21', 11, 8, 902, 1),
('2025-03-21', '2025-04-22', 2, 9, 903, 1),
('2025-02-20', '2025-04-23', 11, 10, 904, 1),
('2025-03-17', '2025-04-24', 2, 7, 905, 1),
('2025-03-01', '2025-04-25', 15, 8, 906, 1),
('2025-02-28', '2025-04-26', 3, 9, 907, 1),
('2025-03-31', '2025-04-27', 19, 10, 908, 2),
('2025-04-02', '2025-04-28', 5, 9, 909, 2),
('2025-04-03', '2025-04-29', 19, 10, 910, 2);

INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES
(1, 1, 2),
(1, 2, 2),
(2, 3, 1),
(2, 4, 1),
(3, 5, 10),
(3, 6, 10),
(4, 7, 5),
(4, 8, 4),
(5, 9, 2),
(5, 10, 2),
(6, 1, 2),
(6, 2, 2),
(7, 3, 1),
(7, 4, 1),
(8, 5, 10),
(8, 6, 10),
(9, 7, 5),
(9, 8, 4),
(10, 9, 2),
(10, 10, 2);

GO
