CREATE TABLE dbo.Cars
(
    VIN nchar(10) NOT NULL PRIMARY KEY,
    Make nchar(10) NOT NULL,
    Model nchar(10) NOT NULL,
    [Year] int NOT NULL,
    Price decimal(18, 2) NOT NULL
);
