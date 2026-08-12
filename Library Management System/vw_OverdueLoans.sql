USE [Library]
GO

/****** Object:  View [dbo].[vw_OverdueLoans]    Script Date: 5/22/2026 4:40:33 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



ALTER VIEW [dbo].[vw_OverdueLoans]
WITH SCHEMABINDING 
AS
SELECT l.LoanID AS [LoanID], u.MemberNumber AS [Member ID], u.LastName AS [Last Name], u.FirstName AS [First Name], u.FirstName + ' ' + u.LastName AS [Full Member Name], b.Title AS [Book Title], a.FirstName + ' ' + a.LastName AS [Author Name], l.CheckinDate AS [Check-in Date], l.CheckoutDate AS [Check-out Date], l.DueDate AS [Due Date], b.BookID
FROM   dbo.Authors AS a INNER JOIN
             dbo.Books AS b ON a.AuthorID = b.AuthorID INNER JOIN
             dbo.Loans AS l ON b.BookID = l.BookID INNER JOIN
             dbo.Users AS u ON l.UserID = u.UserID
WHERE (l.CheckinDate IS NULL) AND (l.DueDate < CAST(GETDATE() AS DATE)) AND u.IsActive = 1
GO


