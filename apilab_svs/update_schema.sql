USE apilab;
GO

-- 1. Create ParameterGroups table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ParameterGroups')
BEGIN
    CREATE TABLE ParameterGroups (
        Id INT IDENTITY(1,1) PRIMARY KEY
    );
END
GO

-- 2. Modify APIs table (Change parameter_group_id to INT)
-- First, if parameter_group_id is perfectly clean and only has numbers/nulls, we can simply alter the column.
-- We might need to drop existing constraints if any prior to altering
BEGIN TRY
    ALTER TABLE APIs ALTER COLUMN parameter_group_id INT;
END TRY
BEGIN CATCH
    PRINT 'Could not alter parameter_group_id on APIs directly. Make sure data is convertible.';
END CATCH
GO

-- 3. Modify Parameters table
-- It has no Primary Key. Let's add an Id column.
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Parameters') AND name = 'Id')
BEGIN
    ALTER TABLE Parameters ADD Id INT IDENTITY(1,1) PRIMARY KEY;
END
GO

-- Optional: Add Foreign Key constraints to ensure data integrity
-- (Ignoring for now if existing dirty data exists, but ideally these would be added)
-- ALTER TABLE Parameters ADD CONSTRAINT FK_Parameters_ParameterGroups FOREIGN KEY (parameter_group_id) REFERENCES ParameterGroups(Id);
-- ALTER TABLE APIs ADD CONSTRAINT FK_APIs_ParameterGroups FOREIGN KEY (parameter_group_id) REFERENCES ParameterGroups(Id);
