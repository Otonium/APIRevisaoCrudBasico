CREATE DATABASE LojaDb;

USE LojaDb;
GO

CREATE TABLE Produtos (
	Id INT IDENTITY(1,1) PRIMARY KEY,
	Nome NVARCHAR(100) NOT NULL,
	Preco DECIMAL(10,2) NOT NULL
);
GO

INSERT INTO Produtos (Nome, Preco)
VALUES ('Camiseta', 49.99),
	   ('Caneca', 29.99);

SELECT * FROM Produtos;