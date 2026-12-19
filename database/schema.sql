CREATE DATABASE BookWorld;
GO

USE BookWorld;
GO

CREATE TABLE Books (
    BookID INT PRIMARY KEY IDENTITY(1,1),
    Slug NVARCHAR(100) NOT NULL UNIQUE,
    Title NVARCHAR(200) NOT NULL,
    Author NVARCHAR(200) NOT NULL,
    Genre NVARCHAR(200),
    PublicationYear NVARCHAR(30),
    Description NVARCHAR(MAX),
    Cover NVARCHAR(500),
    Symbol NVARCHAR(10),
    Tagline NVARCHAR(500),
    CreatedAt DATETIME2 DEFAULT SYSDATETIME()
);

go

CREATE TABLE Chapters (
    ChapterID INT PRIMARY KEY IDENTITY(1,1),
    BookID INT NOT NULL,
    ChapterNumber INT NOT NULL,
    Title NVARCHAR(300) NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,

    FOREIGN KEY (BookID) REFERENCES Books(BookID),
    UNIQUE (BookID, ChapterNumber)
);

go


