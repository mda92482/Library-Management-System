USE [Library]
GO

/****** Object:  StoredProcedure [dbo].[sp_SearchMembers]    Script Date: 3/31/2026 5:30:31 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
ALTER PROCEDURE [dbo].[sp_SearchMembers] 
	-- Add the parameters for the stored procedure here
	@LastName NVARCHAR(25) = NULL,
	@FirstName NVARCHAR(25) = NULL,
	@PageNumber INT,
	@PageSize INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
WITH CombinedLoans AS (
    SELECT [Member ID], [Full Member Name], [Book Title], [Author Name], [Check-in Date], [Check-out Date], [Due Date], 'Active' AS [Loan Status], [Last Name], [First Name]
    FROM dbo.vw_ActiveLoans
    UNION
    SELECT [Member ID], [Full Member Name], [Book Title], [Author Name], [Check-in Date], [Check-out Date], [Due Date], 'Overdue' AS [Loan Status], [Last Name], [First Name]
    FROM dbo.vw_OverdueLoans
    UNION
    SELECT [Member ID], [Full Member Name], NULL, NULL, NULL, NULL, NULL, 'No Active Loans' AS [Loan Status], [Last Name], [First Name]
    FROM dbo.vw_NoActiveLoans
)
SELECT [Member ID], [Full Member Name], [Book Title], [Author Name], [Check-in Date], [Check-out Date], [Due Date], [Loan Status]
FROM CombinedLoans
WHERE (@LastName IS NULL OR [Last Name] LIKE '%' + @LastName + '%') 
  AND (@FirstName IS NULL OR [First Name] LIKE '%' + @FirstName + '%')
ORDER BY [Full Member Name] -- Required for OFFSET/FETCH
OFFSET (@PageNumber - 1) * @PageSize ROWS
FETCH NEXT @PageSize ROWS ONLY

Select COUNT(*) AS [Total Members] FROM dbo.Users

END



