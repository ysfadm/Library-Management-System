-- Create LibraryDB Database
-- Run this script in SQL Server Management Studio or using sqlcmd

-- Check if database exists and create it
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'LibraryDB')
BEGIN
    CREATE DATABASE LibraryDB;
    PRINT 'Database LibraryDB created successfully!';
END
ELSE
BEGIN
    PRINT 'Database LibraryDB already exists.';
END
GO

USE LibraryDB;
GO

-- The application will create tables automatically on first run
PRINT 'Database is ready. Run the application to create tables.';
