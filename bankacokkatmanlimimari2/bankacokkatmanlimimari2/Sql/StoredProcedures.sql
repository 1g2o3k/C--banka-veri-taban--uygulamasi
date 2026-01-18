

IF DB_ID('BankaVT') IS NULL
BEGIN
    CREATE DATABASE BankaVT;
END
GO
USE BankaVT;
GO

-- Drop existing tables (for script idempotency)
IF OBJECT_ID('dbo.tbhesapHar','U') IS NOT NULL DROP TABLE dbo.tbhesapHar;
IF OBJECT_ID('dbo.tbhesap','U') IS NOT NULL DROP TABLE dbo.tbhesap;
IF OBJECT_ID('dbo.tbislemturu','U') IS NOT NULL DROP TABLE dbo.tbislemturu;
IF OBJECT_ID('dbo.tbmusteri','U') IS NOT NULL DROP TABLE dbo.tbmusteri;
GO

-- Create customers table
CREATE TABLE dbo.tbmusteri
(
    Musid INT IDENTITY(1,1) PRIMARY KEY,
    Musad NVARCHAR(100) NOT NULL
);
GO

-- Create accounts table
CREATE TABLE dbo.tbhesap
(
    hesapid INT IDENTITY(1,1) PRIMARY KEY,
    musid INT NOT NULL,
    bakiye DECIMAL(18,2) NOT NULL DEFAULT(0),
    CONSTRAINT FK_tbhesap_tbmusteri FOREIGN KEY (musid) REFERENCES dbo.tbmusteri(Musid)
);
GO

-- Create transaction types table
CREATE TABLE dbo.tbislemturu
(
    turid INT IDENTITY(1,1) PRIMARY KEY,
    turad NVARCHAR(50) NOT NULL
);
GO

-- Create account transactions history table
CREATE TABLE dbo.tbhesapHar
(
    islemid INT IDENTITY(1,1) PRIMARY KEY,
    gonhesap INT NOT NULL,
    alhesap INT NOT NULL,
    islemturu INT NOT NULL,
    tutar DECIMAL(18,2) NOT NULL,
    tarih DATETIME NOT NULL DEFAULT(GETDATE()),
    CONSTRAINT FK_tbhesapHar_gonhesap FOREIGN KEY (gonhesap) REFERENCES dbo.tbhesap(hesapid),
    CONSTRAINT FK_tbhesapHar_alhesap FOREIGN KEY (alhesap) REFERENCES dbo.tbhesap(hesapid),
    CONSTRAINT FK_tbhesapHar_islemturu FOREIGN KEY (islemturu) REFERENCES dbo.tbislemturu(turid)
);
GO

-- Optional sample data
INSERT INTO dbo.tbmusteri (Musad) VALUES (N'Ali Veli'), ('Ay?e Y?lmaz');
INSERT INTO dbo.tbislemturu (turad) VALUES (N'Havale'), ('EFT'), (N'Ödeme');
INSERT INTO dbo.tbhesap (musid, bakiye) VALUES (1, 1000.00), (1, 500.00), (2, 2000.00);
GO


-- Stored procedure: usp_HesapHareketEkle
IF OBJECT_ID('dbo.usp_HesapHareketEkle', 'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_HesapHareketEkle
GO
CREATE PROCEDURE dbo.usp_HesapHareketEkle
    @gonhesap INT,
    @alhesap INT,
    @islemturu INT,
    @tutar DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO tbhesapHar (gonhesap, alhesap, islemturu, tutar)
    VALUES (@gonhesap, @alhesap, @islemturu, @tutar);
END
GO

-- Stored procedure: usp_GonderenHareketListele
IF OBJECT_ID('dbo.usp_GonderenHareketListele', 'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_GonderenHareketListele
GO
CREATE PROCEDURE dbo.usp_GonderenHareketListele
    @musid INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT h.islemid, h.gonhesap, h.alhesap, h.islemturu, h.tutar, h.tarih
    FROM tbhesapHar h
    INNER JOIN tbhesap he ON h.gonhesap = he.hesapid
    WHERE he.musid = @musid
    ORDER BY h.tarih DESC;
END
GO

-- Stored procedure: usp_TarihAraligiListele
IF OBJECT_ID('dbo.usp_TarihAraligiListele', 'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_TarihAraligiListele
GO
CREATE PROCEDURE dbo.usp_TarihAraligiListele
    @start DATETIME,
    @end DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT islemid, gonhesap, alhesap, islemturu, tutar, tarih
    FROM tbhesapHar
    WHERE tarih >= @start AND tarih <= @end
    ORDER BY tarih DESC;
END
GO
