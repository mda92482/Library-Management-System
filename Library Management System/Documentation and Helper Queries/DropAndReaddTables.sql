-- 1. DROP PHASE (Reverse order of dependencies)
IF OBJECT_ID('Loans', 'U') IS NOT NULL DROP TABLE [Loans];
IF OBJECT_ID('Books', 'U') IS NOT NULL DROP TABLE [Books];
IF OBJECT_ID('Users', 'U') IS NOT NULL DROP TABLE [Users];
IF OBJECT_ID('Authors', 'U') IS NOT NULL DROP TABLE [Authors];
IF OBJECT_ID('Genres', 'U') IS NOT NULL DROP TABLE [Genres];
GO

-- 2. CREATE PHASE (Parents first)
CREATE TABLE [Genres] (
    [GenreID] INT IDENTITY(1,1) PRIMARY KEY,
    [GenreName] NVARCHAR(25) NOT NULL
);

CREATE TABLE [Authors] (
    [AuthorID] INT IDENTITY(1,1) PRIMARY KEY,
    [LastName] NVARCHAR(25) NOT NULL,
    [FirstName] NVARCHAR(25) NOT NULL
);

CREATE TABLE [Users] (
    [UserID] INT IDENTITY(1,1) PRIMARY KEY,
    [LastName] NVARCHAR(25) NOT NULL,
    [FirstName] NVARCHAR(25) NOT NULL,
    [Email] NVARCHAR(100) UNIQUE NOT NULL,    -- Collision Protection
    [MemberNumber] NVARCHAR(20) UNIQUE NOT NULL, -- Barcode/Library ID
    [IsActive] BIT NOT NULL DEFAULT 1 -- Is the user active?
);

-- 3. CREATE PHASE (Children last)
CREATE TABLE [Books] (
    [BookID] INT IDENTITY(1,1) PRIMARY KEY,
    [Title] NVARCHAR(50) NOT NULL,
    [AuthorID] INT FOREIGN KEY REFERENCES [Authors]([AuthorID]),
    [GenreID] INT FOREIGN KEY REFERENCES [Genres]([GenreID]),
    [Status] NVARCHAR(25)
);

CREATE TABLE [Loans] (
    [LoanID] INT IDENTITY(1,1) PRIMARY KEY,
    [UserID] INT FOREIGN KEY REFERENCES [Users]([UserID]),
    [BookID] INT FOREIGN KEY REFERENCES [Books]([BookID]),
    [CheckinDate] DATE,
    [CheckoutDate] DATE,
    [DueDate] DATE
);
GO