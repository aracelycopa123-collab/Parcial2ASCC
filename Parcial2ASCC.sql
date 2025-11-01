CREATE DATABASE Parcial2ASCC;
GO

USE Parcial2ASCC;
GO

CREATE LOGIN usrparcial2
WITH PASSWORD = '12345678';


CREATE USER usrparcial2
FOR LOGIN usrparcial2;

-- Darle permisos de lectura y escritura
ALTER ROLE db_datareader ADD MEMBER usrparcial2;
ALTER ROLE db_datawriter ADD MEMBER usrparcial2;

CREATE TABLE Canal (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL,
    Frecuencia VARCHAR(20) NOT NULL,
    Estado SMALLINT NOT NULL
);
GO

CREATE TABLE Programa (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    IdCanal INT NOT NULL,
    Titulo VARCHAR(100) NOT NULL,
    Descripcion VARCHAR(250) NOT NULL,
    Duracion INT NOT NULL,
    Productor VARCHAR(100) NOT NULL,
    FechaEstreno DATE NOT NULL,
    Estado SMALLINT NOT NULL,
    CONSTRAINT FK_Programa_Canal FOREIGN KEY (IdCanal)
        REFERENCES Canal(Id)
        ON DELETE NO ACTION
        ON UPDATE CASCADE
);
GO
SELECT * FROM Canal;

