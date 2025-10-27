-- SQL Server Database Setup Script for Multi Socket Application
-- This script creates the database and Users table

-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'MultiSocketDB')
BEGIN
    CREATE DATABASE MultiSocketDB
END
GO

-- Use the database
USE MultiSocketDB
GO

-- Create Users Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
BEGIN
    CREATE TABLE Users (
        UserId INT PRIMARY KEY IDENTITY(1,1),
        Username NVARCHAR(50) UNIQUE NOT NULL,
        Password NVARCHAR(256) NOT NULL,
        Email NVARCHAR(100) NOT NULL,
        FullName NVARCHAR(100),
        Birthday DATE
    )
END
GO

-- Optional: Insert a test user (username: test, password: test123)
-- Password hash for 'test123': 982d43e2e7ceec4fb5e27e6b7c4d56c1f96945c7c3a77e8fb9c3d2c5e6b8c9e1
-- You can test with other hashes by using the HashHelper.ComputeSha256 method

