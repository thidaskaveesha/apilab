USE apilab;
GO

-- Recreate Parameters Table properly since parameter_group_id was IDENTITY

-- 1. Drop existing table
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Parameters')
BEGIN
    DROP TABLE Parameters;
END
GO

-- 2. Recreate with Id as IDENTITY and parameter_group_id as standard foreign key column
CREATE TABLE Parameters (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    parameter_group_id INT NOT NULL,
    name NVARCHAR(100) NOT NULL,
    type NVARCHAR(50) NOT NULL,
    is_required BIT NOT NULL,
    is_root_parameter BIT NOT NULL,
    root_parameter_id INT NULL,
    CONSTRAINT FK_Parameters_ParameterGroups FOREIGN KEY (parameter_group_id) REFERENCES ParameterGroups(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Parameters_Parameters_Root FOREIGN KEY (root_parameter_id) REFERENCES Parameters(Id)
);
GO
