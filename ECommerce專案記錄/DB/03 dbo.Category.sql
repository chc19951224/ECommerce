USE ECommerceDB
GO

IF OBJECT_ID('dbo.Category', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.Category
	(
		Id				INT IDENTITY(1, 1)	NOT NULL
			CONSTRAINT PK_Category
				PRIMARY KEY(Id),

		[Name]			NVARCHAR(50)		NOT NULL
			CONSTRAINT UQ_Category_Name
				UNIQUE,

		[Description]	NVARCHAR(100)			NULL,

		CreateDatetime	DATETIME2(3)		NOT NULL
			CONSTRAINT DF_Category_CreateDatetime		
				DEFAULT (
					CONVERT (
						DATETIME2(3),
						SYSDATETIMEOFFSET() AT TIME ZONE 'TAIPEI STANDARD TIME'
					)
				),

		UpdateDatetime	DATETIME2(3)		NOT NULL
			CONSTRAINT DF_Category_UpdateDatetime	
				DEFAULT (
					CONVERT (
						DATETIME2(3),
						SYSDATETIMEOFFSET() AT TIME ZONE 'TAIPEI STANDARD TIME'
					)
				)
	)
END