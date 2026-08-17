DECLARE 
	@CommodityGroupID VARCHAR(256); 


CREATE TABLE #SupplierCommodityItemCursorTable(
	[SupplierCommodityItemID] [int] NOT NULL,
	[CommodityGroupID] [varchar](256) NULL,
	[UniqueRegistrationReferenceNumber] [varchar](256) NULL,
	[CommodityCode] [varchar](256) NULL,
	[CreatedDate] [varchar](256) NULL,
	[EditDate] [varchar](256) NULL,
	[LastDateModified] [smalldatetime] NULL,
 CONSTRAINT [PK_SupplierCommodityItem_CursorTable] PRIMARY KEY CLUSTERED 
(
	[SupplierCommodityItemID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]


ALTER TABLE #SupplierCommodityItemCursorTable ADD  DEFAULT (getdate()) FOR [LastDateModified]

CREATE NONCLUSTERED COLUMNSTORE INDEX [NonClusteredColumnStoreIndex-SupplierCommodityItemID_CommodityGroupID] ON #SupplierCommodityItemCursorTable
(
	[SupplierCommodityItemID],
	[CommodityGroupID]
)WITH (DROP_EXISTING = OFF)

CREATE NONCLUSTERED INDEX [IX_SupplierCommodityItem_CommodityGroupID] ON #SupplierCommodityItemCursorTable
(
	[CommodityGroupID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)

DECLARE cursor_SupplierCommodityGroup CURSOR
FOR SELECT TOP 50000
		CommodityGroupID 
	FROM 
		SupplierCommodityGroup

OPEN cursor_SupplierCommodityGroup;

FETCH FROM cursor_SupplierCommodityGroup INTO 
	@CommodityGroupID;

WHILE @@FETCH_STATUS = 0
	BEGIN
		INSERT INTO #SupplierCommodityItemCursorTable
		SELECT SupplierCommodityItemID
			,[CommodityGroupID]
			,[UniqueRegistrationReferenceNumber]
			,[CommodityCode]
			,[CreatedDate]
			,[EditDate]
			,[LastDateModified]
		FROM SupplierCommodityItem
		WHERE CommodityGroupID = @CommodityGroupID

		FETCH NEXT FROM cursor_SupplierCommodityGroup INTO 
			@CommodityGroupID;
	END;

CLOSE cursor_SupplierCommodityGroup;

DEALLOCATE cursor_SupplierCommodityGroup;

SELECT * FROM #SupplierCommodityItemCursorTable
DROP TABLE #SupplierCommodityItemCursorTable