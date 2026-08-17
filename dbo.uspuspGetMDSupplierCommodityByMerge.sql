USE [CSDCRMAdapter]
GO
/****** Object:  StoredProcedure [dbo].[uspGetMDSupplierCommodityByMerge]    Script Date: 11/13/2020 10:49:59 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
ALTER PROCEDURE [dbo].[uspGetMDSupplierCommodityByMerge]
	-- Add the parameters for the stored procedure here
	@StartCount bigint = 0,
	@EndCount bigint = 10000,
	@Batch bigint = 1000000
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	SET FMTONLY OFF-------------------------------
	--Start: Clear Temp Tables
	-------------------------------

	IF OBJECT_ID('tempdb..#LatestCommodityItems') IS NOT NULL DROP TABLE #LatestCommodityItems
	-------------------------------
	--End: Clear Temp Tables
	-------------------------------
	-------------------------------
	--Start: Temp Results Setup
	-------------------------------

	CREATE TABLE #LatestCommodityItems(
		[SupplierCommodityItemID] [int] NOT NULL,
		[CommodityGroupID] [varchar](256) NULL,
		[UniqueRegistrationReferenceNumber] [varchar](256) NULL,
		[CommodityCode] [varchar](256) NULL,
		[CreatedDate] [varchar](256) NULL,
		[EditDate] [varchar](256) NULL,
		[LastDateModified] [smalldatetime] NULL,
	 CONSTRAINT [PK_LatestCommodities_SupplierCommodityItem] PRIMARY KEY CLUSTERED 
	(
		[SupplierCommodityItemID] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]


	ALTER TABLE #LatestCommodityItems ADD  DEFAULT (getdate()) FOR [LastDateModified]

	CREATE NONCLUSTERED COLUMNSTORE INDEX [NonClusteredColumnStoreIndex-SupplierCommodityItemID_CommodityGroupID] ON #LatestCommodityItems
	(
		[SupplierCommodityItemID],
		[CommodityGroupID]
	)WITH (DROP_EXISTING = OFF)

	CREATE NONCLUSTERED INDEX [IX_SupplierCommodityItem_CommodityGroupID] ON #LatestCommodityItems
	(
		[CommodityGroupID] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
	-------------------------------
	--End: Temp Results Setup
	-------------------------------
	-------------------------------
	--Start: Variables
	-------------------------------

	DECLARE @Done bit = 0
	DECLARE @RowsDone bigint = 0
	DECLARE @TotalItems bigint
	DECLARE @Message varchar(500)
	


	EXEC @TotalItems = [dbo].[uspGetMDSupplierCommodityGroupItemsCount]

	DECLARE  @CommodityGroups TABLE ([CommodityGroupID] [varchar](256) NULL)
	

	INSERT INTO @CommodityGroups
	SELECT DISTINCT c.[CommodityGroupID]
	FROM 
	(
		select [CommodityGroupID], DENSE_RANK() OVER (ORDER BY [CommodityGroupID]) as dRank
		FROM [CSDStgV2_Sync].[dbo].[SupplierCommodityGroup] (NOLOCK)
		WHERE [CommodityGroupID] != ''
	
	) c
	WHERE c.dRank < @EndCount
	AND C.dRank >= @StartCount
	-------------------------------
	--End: Variables
	-------------------------------

	WHILE(@Done = 0)
	BEGIN
	

		SET @Message = 'Rows: '+cast(@RowsDone as varchar(10))+' / ' +cast(@TotalItems as varchar(10))
		RAISERROR(@Message, 0, 1) WITH NOWAIT;

	

		MERGE #LatestCommodityItems AS [Target]
			  USING (
					SELECT  
					 ci.[SupplierCommodityItemID]
					,ci.[CommodityGroupID]
					,ci.[UniqueRegistrationReferenceNumber]
					,ci.[CommodityCode]
					,ci.[CreatedDate]
					,ci.[EditDate]
					,ci.[LastDateModified]

					FROM [CSDStgV2_Sync].[dbo].SupplierCommodityItem ci 
					ORDER  by ci.[SupplierCommodityItemID]
					OFFSET @RowsDone +1 ROWS
					FETCH NEXT @Batch ROWS ONLY
			  ) AS [Source]
			  ON 
				[Target].CommodityGroupID = [Source].CommodityGroupID
				AND [Target].CommodityCode = [Source].CommodityCode
			  WHEN MATCHED THEN 
				UPDATE SET [Target].SupplierCommodityItemID = [Source].SupplierCommodityItemID,
						   [Target].[CommodityGroupID] = Source.[CommodityGroupID],
						   [Target].CommodityCode = [Source].CommodityCode,
						   [Target].UniqueRegistrationReferenceNumber = Source.UniqueRegistrationReferenceNumber,
						   [Target].CreatedDate = Source.CreatedDate,
						   [Target].EditDate = Source.EditDate,
						   [Target].LastDateModified = Source.LastDateModified
			  WHEN NOT MATCHED THEN 
				INSERT 	(
					   [SupplierCommodityItemID]
					  ,[CommodityGroupID]
					  ,[CommodityCode]
					  ,[UniqueRegistrationReferenceNumber]
					  ,[CreatedDate]
					  ,[EditDate]
					  ,[LastDateModified]
				) VALUES (
					[Source].SupplierCommodityItemID,
					[Source].[CommodityGroupID],
					[Source].CommodityCode,
					[Source].UniqueRegistrationReferenceNumber,
					[Source].CreatedDate,
					[Source].EditDate,
					[Source].LastDateModified
					);

		SET @RowsDone = @RowsDone + @Batch

		IF (@RowsDone >= @TotalItems)
		BEGIN
			SET @Done = 1
		END

	
	END

	SELECT *
	FROM #LatestCommodityItems
END
