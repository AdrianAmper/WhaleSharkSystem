-- ============================================================
-- Smart Tourism System for Oslob Whale Shark Watching
-- Database Setup Script
-- Run this in SQL Server Management Studio (SSMS)
-- ============================================================

CREATE DATABASE WhaleSharkDB;
GO

USE WhaleSharkDB;
GO

-- 1. TOURIST TABLE
CREATE TABLE Tourist (
    touristID     INT IDENTITY(1,1) PRIMARY KEY,
    fullName      NVARCHAR(100)  NOT NULL,
    contactNum    NVARCHAR(20)   NOT NULL,
    email         NVARCHAR(100),
    nationality   NVARCHAR(50),
    dateRegistered DATETIME DEFAULT GETDATE()
);
GO

-- 2. TOUR GUIDE TABLE
CREATE TABLE TourGuide (
    guideID       INT IDENTITY(1,1) PRIMARY KEY,
    guideName     NVARCHAR(100)  NOT NULL,
    contactNum    NVARCHAR(20)   NOT NULL,
    licenseNo     NVARCHAR(50)   NOT NULL,
    isAvailable   BIT DEFAULT 1
);
GO

-- 3. BOOKING TABLE
CREATE TABLE Booking (
    bookingID     INT IDENTITY(1,1) PRIMARY KEY,
    touristID     INT NOT NULL FOREIGN KEY REFERENCES Tourist(touristID),
    guideID       INT FOREIGN KEY REFERENCES TourGuide(guideID),
    bookingDate   DATE NOT NULL,
    timeSlot      NVARCHAR(20),
    status        NVARCHAR(20) DEFAULT 'Pending',  -- Pending, Confirmed, Cancelled
    dateCreated   DATETIME DEFAULT GETDATE()
);
GO

-- 4. FEEDBACK TABLE
CREATE TABLE Feedback (
    feedbackID    INT IDENTITY(1,1) PRIMARY KEY,
    touristID     INT NOT NULL FOREIGN KEY REFERENCES Tourist(touristID),
    bookingID     INT FOREIGN KEY REFERENCES Booking(bookingID),
    rating        INT CHECK (rating BETWEEN 1 AND 5),
    comments      NVARCHAR(500),
    dateGiven     DATETIME DEFAULT GETDATE()
);
GO

-- Sample Data
INSERT INTO TourGuide (guideName, contactNum, licenseNo) VALUES
('Juan dela Cruz', '09171234567', 'OWS-001'),
('Maria Santos',   '09181234567', 'OWS-002'),
('Pedro Reyes',    '09191234567', 'OWS-003');
GO

PRINT 'WhaleSharkDB setup complete!';
GO
