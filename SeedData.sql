-- Seed Data for Country Explorer
-- Run this script against your CountryExplorerDb database

USE CountryExplorerDb;
GO

-- Clear existing data (optional)
-- DELETE FROM [dbo].[Countries];
-- GO

-- Insert seed data
SET IDENTITY_INSERT [dbo].[Countries] ON;
GO

INSERT INTO [dbo].[Countries] 
    ([Id], [Name], [FlagUrl], [Population], [Capital], [LastUpdated])
VALUES
(1, 'South Africa', 'https://flagsapi.com/ZA/flat/64.png', 60000000, 'Pretoria', SYSDATETIME()),
(2, 'United States', 'https://flagsapi.com/US/flat/64.png', 331000000, 'Washington, D.C.', SYSDATETIME()),
(3, 'India', 'https://flagsapi.com/IN/flat/64.png', 1400000000, 'New Delhi', SYSDATETIME()),
(4, 'Brazil', 'https://flagsapi.com/BR/flat/64.png', 214000000, 'Brasília', SYSDATETIME()),
(5, 'United Kingdom', 'https://flagsapi.com/GB/flat/64.png', 67000000, 'London', SYSDATETIME()),
(6, 'Germany', 'https://flagsapi.com/DE/flat/64.png', 83000000, 'Berlin', SYSDATETIME()),
(7, 'France', 'https://flagsapi.com/FR/flat/64.png', 65000000, 'Paris', SYSDATETIME()),
(8, 'Australia', 'https://flagsapi.com/AU/flat/64.png', 26000000, 'Canberra', SYSDATETIME()),
(9, 'Japan', 'https://flagsapi.com/JP/flat/64.png', 125000000, 'Tokyo', SYSDATETIME()),
(10, 'Canada', 'https://flagsapi.com/CA/flat/64.png', 39000000, 'Ottawa', SYSDATETIME());

SET IDENTITY_INSERT [dbo].[Countries] OFF;
GO

-- Verify the data
SELECT * FROM [dbo].[Countries];
GO
