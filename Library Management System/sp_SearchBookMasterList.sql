USE [Library]
GO

/****** Object:  StoredProcedure [dbo].[sp_SearchBookMasterList]    Script Date: 3/31/2026 5:04:16 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[sp_SearchBookMasterList]
	-- Add the parameters for the stored procedure here
	@Title AS NVARCHAR(50) = NULL, 
	@AuthorLastName AS NVARCHAR(25) = NULL,
	@GenreName AS NVARCHAR(25) = NULL,
	@PageSize AS INT,
	@PageNumber AS INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT Title, FirstName + ' ' + LastName AS AuthorName, GenreName, Status
    FROM vw_BookMasterList
    WHERE (@Title IS NULL OR Title LIKE '%' + @Title + '%')
      AND (@AuthorLastName IS NULL OR LastName LIKE '%' + @AuthorLastName + '%')
      AND (@GenreName IS NULL OR GenreName LIKE '%' + @GenreName + '%')
    ORDER BY Title
	OFFSET (@PageNumber - 1) * @PageSize ROWS
	FETCH NEXT @PageSize ROWS ONLY;
END


