USE [Library]
GO

/****** Object:  View [dbo].[vw_NoActiveLoans]    Script Date: 5/22/2026 4:36:50 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



ALTER VIEW [dbo].[vw_NoActiveLoans]
WITH SCHEMABINDING 
AS
SELECT MemberNumber AS [Member ID], LastName AS [Last Name], FirstName AS [First Name], FirstName + ' ' + LastName AS [Full Member Name]
FROM dbo.Users
WHERE IsActive = 1 AND MemberNumber NOT IN (SELECT [Member ID] 
                              FROM dbo.vw_ActiveLoans
                              UNION
                              SELECT [Member ID]
                              FROM dbo.vw_OverdueLoans)
GO


