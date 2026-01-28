-- database.sql
-- Esquema de base de datos para SafeVault
-- This script creates the Users table with proper structure for secure data management

-- Crear tabla Users
CREATE TABLE Users (
    UserID INT PRIMARY KEY AUTO_INCREMENT,
    Username VARCHAR(100) NOT NULL UNIQUE,
    Email VARCHAR(100) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    PasswordSalt VARCHAR(255) NOT NULL,
    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    LastModifiedDate DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    IsActive BIT DEFAULT 1,
    INDEX idx_username (Username),
    INDEX idx_email (Email),
    INDEX idx_created_date (CreatedDate)
);

-- Crear tabla para registrar intentos de login (auditoría)
CREATE TABLE LoginAttempts (
    AttemptID INT PRIMARY KEY AUTO_INCREMENT,
    UserID INT,
    AttemptDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    IsSuccessful BIT,
    IPAddress VARCHAR(45),
    UserAgent VARCHAR(500),
    FOREIGN KEY (UserID) REFERENCES Users(UserID),
    INDEX idx_user_id (UserID),
    INDEX idx_attempt_date (AttemptDate)
);

-- Crear tabla para registrar cambios (auditoría)
CREATE TABLE AuditLog (
    LogID INT PRIMARY KEY AUTO_INCREMENT,
    UserID INT,
    Action VARCHAR(100),
    TableName VARCHAR(100),
    ChangedData JSON,
    ChangeDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (UserID) REFERENCES Users(UserID),
    INDEX idx_user_id (UserID),
    INDEX idx_change_date (ChangeDate)
);
