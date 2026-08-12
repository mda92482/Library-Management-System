USE [Library] GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE sp_GetBookProfile 
	-- Add the parameters for the stored procedure here
	@BookID INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT BookID, Title, LastName, FirstName, GenreName, Status FROM vw_BookMasterList
	WHERE BookID = @BookID
END
GO
