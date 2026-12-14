USE ECommerceDB
GO

IF OBJECT_ID('dbo.CategoryImage', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.CategoryImage (
		Id				INT IDENTITY(1, 1)		NOT NULL
			CONSTRAINT PK_CategoryImage
				PRIMARY KEY(Id),

		CategoryId		INT						NOT NULL
			CONSTRAINT FK_CategoryImage_CategoryId
				FOREIGN KEY(CategoryId)
				REFERENCES dbo.Category(Id)
					ON DELETE CASCADE,

		ImagePath		NVARCHAR(500)			NOT NULL,

		CreateDatetime	DATETIME2(3)			NOT NULL
			CONSTRAINT DF_CategoryImage_CreateDatetime
				DEFAULT (
					CONVERT (
						DATETIME2(3),
						SYSDATETIMEOFFSET() AT TIME ZONE 'TAIPEI STANDARD TIME'
					)
				),

		UpdateDatetime	DATETIME2(3)			NOT NULL
			CONSTRAINT DF_CategoryImage_UpdateDatetime	
				DEFAULT (
					CONVERT (
						DATETIME2(3),
						SYSDATETIMEOFFSET() AT TIME ZONE 'TAIPEI STANDARD TIME'
					)
				),
	)
END

IF NOT EXISTS (
	SELECT *
	FROM sys.indexes AS I
	WHERE I.name = 'IDX_CategoryImage_CategoryId'
)
BEGIN
	CREATE INDEX IDX_CategoryImage_CategoryId
	ON dbo.CategoryImage(CategoryId)
END