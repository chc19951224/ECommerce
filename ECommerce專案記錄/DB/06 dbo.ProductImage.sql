USE ECommerceDB
GO

IF OBJECT_ID('dbo.ProductImage', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.ProductImage (
		Id				INT IDENTITY(1, 1)		NOT NULL
			CONSTRAINT PK_ProductImage
				PRIMARY KEY (Id),

		ProductId		INT						NOT NULL
			CONSTRAINT FK_ProductImage_ProductId
				FOREIGN KEY (ProductId)
				REFERENCES dbo.Product(Id)
					ON DELETE CASCADE,

		ImagePath		NVARCHAR(500)			NOT NULL,

		CreateDatetime	DATETIME2(3)			NOT NULL
			CONSTRAINT DF_ProductImage_CreateDatetime
				DEFAULT (
					CONVERT (
						DATETIME2(3),
						SYSDATETIMEOFFSET() AT TIME ZONE 'TAIPEI STANDARD TIME'
					)
				),

		UpdateDatetime	DATETIME2(3)			NOT NULL
			CONSTRAINT DF_ProductImage_UpdateDatetime	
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
	WHERE I.name = 'IDX_ProductImage_ProductId'
)
BEGIN
	CREATE INDEX IDX_ProductImage_ProductId
		ON dbo.ProductImage(ProductId)
END