CREATE TABLE kategoriya_gruza (
    ID_kategorii_gruza SERIAL PRIMARY KEY,
    Naimenovanie VARCHAR(100) NOT NULL
);

CREATE TABLE marka (
    ID_marki SERIAL PRIMARY KEY,
    Naimenovanie VARCHAR(100) NOT NULL
);

CREATE TABLE tip_pricepa (
    ID_tipa_pricepa SERIAL PRIMARY KEY,
    Naimenovanie VARCHAR(100) NOT NULL
);

CREATE TABLE status (
    ID_statusa SERIAL PRIMARY KEY,
    Naimenovanie VARCHAR(50) NOT NULL
);

CREATE TABLE tip_polzovatelya (
    ID_tipa_polzovatelya SERIAL PRIMARY KEY,
    Naimenovanie VARCHAR(50) NOT NULL
);

CREATE TABLE sposob_oplaty (
    ID_sposoba_oplaty SERIAL PRIMARY KEY,
    Naimenovanie VARCHAR(50) NOT NULL
);

CREATE TABLE avtorizatsiya (
    ID_avtorizacii SERIAL PRIMARY KEY,
    Login VARCHAR(50) UNIQUE NOT NULL,
    Parol VARCHAR(255) NOT NULL
);

CREATE TABLE polzovatel (
    ID_polzovatelya SERIAL PRIMARY KEY,
    Familiya VARCHAR(50) NOT NULL,
    Imya VARCHAR(50) NOT NULL,
    Otchestvo VARCHAR(50),
    Data_rozhdeniya DATE,
    Kontaktnyy_telefon VARCHAR(20),
    Email VARCHAR(100) UNIQUE,
    ID_tipa_polzovatelya INTEGER REFERENCES tip_polzovatelya(ID_tipa_polzovatelya),
    ID_avtorizacii INTEGER UNIQUE REFERENCES avtorizatsiya(ID_avtorizacii)
);

CREATE TABLE voditelskoe_udostoverenie (
    ID_voditelskogo_udostovereniya SERIAL PRIMARY KEY,
    ID_polzovatelya INTEGER NOT NULL REFERENCES polzovatel(ID_polzovatelya),
    Seriya_i_nomer VARCHAR(20) UNIQUE NOT NULL,
    Data_vydachi DATE NOT NULL,
    Data_okonchaniya_sroka DATE NOT NULL,
    Kategoriya VARCHAR(10),
    Status VARCHAR(20)
);

CREATE TABLE gruz (
    ID_gruza SERIAL PRIMARY KEY,
    Opisanie VARCHAR(255),
    Ves DECIMAL(10,2),
    Razmery VARCHAR(50),
    ID_kategorii_gruza INTEGER REFERENCES kategoriya_gruza(ID_kategorii_gruza),
    Status VARCHAR(50)
);

CREATE TABLE oplata (
    ID_oplate SERIAL PRIMARY KEY,
    Summa DECIMAL(10,2) NOT NULL,
    Data DATE NOT NULL,
    ID_sposoba_oplaty INTEGER REFERENCES sposob_oplaty(ID_sposoba_oplaty)
);

CREATE TABLE marshrut (
    ID_marshruta SERIAL PRIMARY KEY,
    Nazvanie VARCHAR(100) NOT NULL,
    Dalnost INTEGER,
    ID_oplate INTEGER REFERENCES oplata(ID_oplate),
    Data_i_vremya TIMESTAMP,
    Adres VARCHAR(255)
);

CREATE TABLE transportnoe_sredstvo (
    ID_transportnogo_sredstva SERIAL PRIMARY KEY,
    ID_marki INTEGER REFERENCES marka(ID_marki),
    Model VARCHAR(50),
    Gosznavato VARCHAR(20) UNIQUE,
    Gruzopodemnost DECIMAL(10,2),
    ID_statusa INTEGER REFERENCES status(ID_statusa),
    ID_polzovatelya INTEGER REFERENCES polzovatel(ID_polzovatelya),
    ID_tipa_pricepa INTEGER REFERENCES tip_pricepa(ID_tipa_pricepa)
);

CREATE TABLE pogruzka (
    ID_pogruzki SERIAL PRIMARY KEY,
    Data_i_vremya TIMESTAMP,
    Adres VARCHAR(255)
);

CREATE TABLE razgruzka (
    ID_razgruzki SERIAL PRIMARY KEY,
    Data_i_vremya TIMESTAMP,
    Adres VARCHAR(255)
);

CREATE TABLE reys (
    ID_reisa SERIAL PRIMARY KEY,
    ID_marshruta INTEGER REFERENCES marshrut(ID_marshruta),
    Data_otpravki DATE NOT NULL,
    Data_vozvrashcheniya DATE,
    ID_transportnogo_sredstva INTEGER REFERENCES transportnoe_sredstvo(ID_transportnogo_sredstva),
    ID_sposoba_oplaty INTEGER REFERENCES sposob_oplaty(ID_sposoba_oplaty)
);

CREATE TABLE trassovyy_list (
    ID_trassovogo_lista SERIAL PRIMARY KEY,
    Nomer_trassovogo_lista VARCHAR(50) UNIQUE NOT NULL,
    Data_sostavleniya DATE NOT NULL,
    ID_razgruzki INTEGER REFERENCES razgruzka(ID_razgruzki),
    ID_pogruzki INTEGER REFERENCES pogruzka(ID_pogruzki),
    ID_gruza INTEGER REFERENCES gruz(ID_gruza),
    ID_transportnogo_sredstva INTEGER REFERENCES transportnoe_sredstvo(ID_transportnogo_sredstva)
);

INSERT INTO kategoriya_gruza (Naimenovanie) VALUES
('Скоропорт'), ('Опасный груз'), ('Крупногабарит'), ('Стандарт'), ('Жидкий груз');

INSERT INTO marka (Naimenovanie) VALUES
('Volvo'), ('Scania'), ('MAN'), ('Mercedes-Benz'), ('DAF');

INSERT INTO tip_pricepa (Naimenovanie) VALUES
('Тентованный'), ('Рефрижератор'), ('Самосвал'), ('Платформа'), ('Автовоз');

INSERT INTO status (Naimenovanie) VALUES
('В пути'), ('Свободен'), ('В ремонте'), ('На загрузке'), ('На разгрузке');

INSERT INTO tip_polzovatelya (Naimenovanie) VALUES
('Водитель'), ('Диспетчер'), ('Логист'), ('Механик'), ('Администратор');

INSERT INTO sposob_oplaty (Naimenovanie) VALUES
('Наличные'), ('Безналичный расчёт'), ('Банковская карта'), ('Электронные деньги'), ('Кредит');

INSERT INTO avtorizatsiya (Login, Parol) VALUES
('driver01', 'pass1234'),
('driver02', 'pass5678'),
('dispatcher1', 'disp123'),
('logist01', 'logPass1'),
('admin_auto', 'admin999');

INSERT INTO polzovatel (Familiya, Imya, Otchestvo, Data_rozhdeniya, Kontaktnyy_telefon, Email, ID_tipa_polzovatelya, ID_avtorizacii) VALUES
('Иванов', 'Иван', 'Иванович', '1985-06-15', '+79123456789', 'ivanov@mail.ru', 1, 1),
('Петров', 'Петр', 'Петрович', '1990-11-22', '+79234567890', 'petrov@ya.ru', 1, 2),
('Сидоров', 'Сидор', 'Сидорович', '1982-03-10', '+79345678901', 'sidorov@yandex.ru', 2, 3),
('Кузнецова', 'Анна', 'Алексеевна', '1995-07-01', '+79456789012', 'anna@log.ru', 3, 4),
('Смирнов', 'Дмитрий', 'Николаевич', '1988-12-05', '+79567890123', 'dmitry@admin.ru', 4, 5);

INSERT INTO voditelskoe_udostoverenie (ID_polzovatelya, Seriya_i_nomer, Data_vydachi, Data_okonchaniya_sroka, Kategoriya, Status) VALUES
(1, '1234 567890', '2015-06-20', '2025-06-20', 'C,E', 'Активно'),
(2, '9876 543210', '2018-11-10', '2028-11-10', 'C', 'Активно'),
(3, '1111 222333', '2010-03-15', '2023-03-15', 'B,C', 'Просрочено'),
(4, '4444 555666', '2020-01-30', '2030-01-30', 'C,E', 'Активно'),
(5, '7777 888999', '2019-12-01', '2029-12-01', 'B', 'Активно');

INSERT INTO gruz (Opisanie, Ves, Razmery, ID_kategorii_gruza, Status) VALUES
('Яблоки свежие', 1200.00, '120x100x150', 1, 'Загружен'),
('Дизельное топливо', 5000.00, 'цистерна 10м3', 5, 'В пути'),
('Станки', 8000.00, '250x200x220', 3, 'На складе'),
('Коробки с товаром', 950.00, '80x60x100', 4, 'Загружен'),
('Аккумуляторы кислотные', 2100.00, '100x100x80', 2, 'В пути');

INSERT INTO oplata (Summa, Data, ID_sposoba_oplaty) VALUES
(15000.00, '2025-03-01', 2),
(22500.50, '2025-03-02', 1),
(8700.00, '2025-03-03', 3),
(34000.00, '2025-03-04', 2),
(5000.75, '2025-03-05', 4);

INSERT INTO marshrut (Nazvanie, Dalnost, ID_oplate, Data_i_vremya, Adres) VALUES
('Москва - Санкт-Петербург', 705, 1, '2025-03-10 08:00:00', 'г. Москва, ул. Транспортная, д.15'),
('Казань - Екатеринбург', 970, 2, '2025-03-15 09:30:00', 'г. Казань, ул. Вокзальная, д.7'),
('Новосибирск - Омск', 660, 3, '2025-03-20 10:00:00', 'г. Новосибирск, ул. Деповская, д.42'),
('Ростов-на-Дону - Краснодар', 250, 4, '2025-03-25 07:45:00', 'г. Ростов-на-Дону, пр. Ленина, д.10'),
('Владивосток - Хабаровск', 760, 5, '2025-04-01 11:00:00', 'г. Владивосток, ул. Портовая, д.8');

INSERT INTO transportnoe_sredstvo (ID_marki, Model, Gosznavato, Gruzopodemnost, ID_statusa, ID_polzovatelya, ID_tipa_pricepa) VALUES
(1, 'FH16', 'А123ВВ777', 20.00, 2, 1, 1),
(2, 'S730', 'В456СС77', 22.50, 1, 2, 2),
(3, 'TGX', 'К789ММ99', 24.00, 4, 3, 1),
(4, 'Actros', 'Х001ХХ99', 21.00, 5, 4, 3),
(5, 'XF105', 'У675УУ50', 21.50, 3, 5, 4);

INSERT INTO pogruzka (Data_i_vremya, Adres) VALUES
('2025-03-10 08:00:00', 'г. Москва, ул. Транспортная, д.15'),
('2025-03-15 09:30:00', 'г. Казань, ул. Вокзальная, д.7'),
('2025-03-20 10:00:00', 'г. Новосибирск, ул. Деповская, д.42'),
('2025-03-25 07:45:00', 'г. Ростов-на-Дону, пр. Ленина, д.10'),
('2025-04-01 11:00:00', 'г. Владивосток, ул. Портовая, д.8');

INSERT INTO razgruzka (Data_i_vremya, Adres) VALUES
('2025-03-12 14:00:00', 'г. Санкт-Петербург, ул. Промышленная, д.5'),
('2025-03-18 16:30:00', 'г. Екатеринбург, ул. Логистическая, д.12'),
('2025-03-23 11:00:00', 'г. Омск, ул. Северная, д.25'),
('2025-03-26 13:15:00', 'г. Краснодар, ул. Привокзальная, д.8'),
('2025-04-05 10:30:00', 'г. Хабаровск, ул. Дальневосточная, д.3');

INSERT INTO reys (ID_marshruta, Data_otpravki, Data_vozvrashcheniya, ID_transportnogo_sredstva, ID_sposoba_oplaty) VALUES
(1, '2025-03-10', '2025-03-12', 2, 2),
(2, '2025-03-15', '2025-03-18', 4, 1),
(3, '2025-03-20', '2025-03-23', 1, 3),
(4, '2025-03-25', '2025-03-26', 3, 2),
(5, '2025-04-01', '2025-04-05', 5, 4);

INSERT INTO trassovyy_list (Nomer_trassovogo_lista, Data_sostavleniya, ID_razgruzki, ID_pogruzki, ID_gruza, ID_transportnogo_sredstva) VALUES
('ТЛ-001', '2025-03-10', 1, 1, 1, 2),
('ТЛ-002', '2025-03-15', 2, 2, 2, 4),
('ТЛ-003', '2025-03-20', 3, 3, 3, 1),
('ТЛ-004', '2025-03-25', 4, 4, 4, 3),
('ТЛ-005', '2025-04-01', 5, 5, 5, 5);