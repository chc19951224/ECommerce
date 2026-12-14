USE ECommerceDB
GO

IF OBJECT_ID('dbo.ProductReview', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.ProductReview (
		Id				INT IDENTITY(1, 1)		NOT NULL,

		UserId			INT						NOT NULL,

		ProductId		INT						NOT NULL,

		Rate			Decimal(2, 1)			NOT	NULL
			CONSTRAINT DF_ProductReview_Rate
				DEFAULT (0.0)
			CONSTRAINT CK_ProductReview_Rate
				CHECK (Rate BETWEEN 0.0 AND 5.0),

		Comment			NVARCHAR(500)				NULL,

		CreateDatetime	DATETIME2(3)			NOT NULL
			CONSTRAINT DF_ProductReview_CreateDatetime
				DEFAULT (
					CONVERT (
						DATETIME2(3),
						SYSDATETIMEOFFSET() AT TIME ZONE 'TAIPEI STANDARD TIME'
					)
				),

		UpdateDatetime	DATETIME2(3)			NOT NULL
			CONSTRAINT DF_ProductReview_UpdateDatetime	
				DEFAULT (
					CONVERT (
						DATETIME2(3),
						SYSDATETIMEOFFSET() AT TIME ZONE 'TAIPEI STANDARD TIME'
					)
				),

		CONSTRAINT PK_ProductReview
			PRIMARY KEY(Id),

		CONSTRAINT FK_ProductReview_ProductId
			FOREIGN KEY(ProductId)
			REFERENCES dbo.[Product](Id),

		CONSTRAINT FK_ProductReview_UserId
			FOREIGN KEY(UserId)
			REFERENCES dbo.[User](Id)
	)
END


IF NOT EXISTS (
	SELECT *
	FROM sys.indexes AS I
	WHERE I.name = 'IDX_ProductReview_ProductId'
)
BEGIN
	CREATE INDEX IDX_ProductReview_ProductId
		ON dbo.ProductReview(ProductId)
END