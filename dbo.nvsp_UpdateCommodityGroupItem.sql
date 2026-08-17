USE [CRMNPA_MSCRM]
GO

/****** Object:  StoredProcedure [dbo].[nvsp_UpdateCommodityGroupItem]    Script Date: 11/10/2020 2:33:35 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[nvsp_UpdateCommodityGroupItem]
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	--doing the update in "layers" because 800k x 80000 is quite expensive
    
	update cgi
	set cgi.nvi_CommodityId = com.nvi_commodityId

	from  nvi_commodityBase com
	join nvi_commoditygroupitemBase cgi on cgi.nvi_CommodityCode = com.nvi_commoditycode
	---------------------
	;with updateComs as
	(
	select cgi.nvi_CommodityId,
		   com.nvi_mdclassId,
		   cgi.nvi_commoditygroupitemid

	from  nvi_commoditygroupitemBase cgi
	join nvi_commodityBase com on cgi.nvi_commodityId = com.nvi_commodityId
	)

	update cgi
	set cgi.nvi_classId = com.nvi_mdclassId

	from  updateComs com
	join nvi_commoditygroupitemBase cgi on cgi.nvi_commoditygroupitemid = com.nvi_commoditygroupitemid
	-----------------
	;with updateCls as
	(
	select cgi.nvi_CommodityId,
		   com.nvi_mdfamilyId,
		   cgi.nvi_commoditygroupitemid

	from  nvi_commoditygroupitemBase cgi
	join nvi_classBase com on cgi.nvi_classId = com.nvi_classId
	)

	update cgi
	set cgi.nvi_FamilyId = com.nvi_mdfamilyId

	from  updateCls com
	join nvi_commoditygroupitemBase cgi on cgi.nvi_commoditygroupitemid = com.nvi_commoditygroupitemid
	-------------------
	;with updateFam as
	(
	select cgi.nvi_CommodityId,
		   fm.nvi_mdsegmentId,
		   cgi.nvi_commoditygroupitemid

	from  nvi_commoditygroupitemBase cgi
	join nvi_familyBase fm on cgi.nvi_FamilyId = fm.nvi_familyId
	)

	update cgi
	set cgi.nvi_SegmentId = com.nvi_mdsegmentId

	from  updateFam com
	join nvi_commoditygroupitemBase cgi on cgi.nvi_commoditygroupitemid = com.nvi_commoditygroupitemid

END

GO


