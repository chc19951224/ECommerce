USE ECommerceDB
GO

IF OBJECT_ID('dbo.Product', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.[Product]
	(
		Id				INT IDENTITY(1, 1)	NOT NULL
			CONSTRAINT PK_Product
				PRIMARY KEY(Id),

		CategoryId		INT					NOT NULL
			CONSTRAINT FK_Product_CategoryId
				FOREIGN KEY(CategoryId)
				REFERENCES dbo.Category(Id),

		Brand			VARCHAR(100)		NOT NULL
			CONSTRAINT UQ_Product_Brand
				UNIQUE,

		[Name]			NVARCHAR(100)		NOT NULL
			CONSTRAINT UQ_Product_Name
				UNIQUE,

		[Description]	NVARCHAR(500)			NULL,

		Price			DECIMAL(10, 1)		NOT NULL
			CONSTRAINT DF_Product_Price			
				DEFAULT(0.0)
			CONSTRAINT CK_Product_Price				
				CHECK(Price >= 0),

		Stock			INT					NOT NULL
			CONSTRAINT DF_Product_Stock				
				DEFAULT(0)
			CONSTRAINT CK_Product_Stock				
				CHECK(Stock >= 0),

		CreateDatetime	DATETIME2(3)		NOT NULL
			CONSTRAINT DF_Product_CreateDatetime		
				DEFAULT (
					CONVERT (
						DATETIME2(3),
						SYSDATETIMEOFFSET() AT TIME ZONE 'TAIPEI STANDARD TIME'
					)
				),

		UpdateDatetime	DATETIME2(3)		NOT NULL
			CONSTRAINT DF_Product_UpdateDatetime	
				DEFAULT (
					CONVERT (
						DATETIME2(3),
						SYSDATETIMEOFFSET() AT TIME ZONE 'TAIPEI STANDARD TIME'
					)
				)
	)
END


IF NOT EXISTS (
	SELECT *
	FROM sys.indexes AS I
	WHERE I.name = 'IDX_Product_CategoryId'
)
BEGIN
	CREATE INDEX IDX_Product_CategoryId
		ON dbo.[Product](CategoryId)
END