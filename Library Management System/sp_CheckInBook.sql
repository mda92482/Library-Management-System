-- ================================================
-- Template generated from Template Explorer using:
-- Create Procedure (New Menu).SQL
--
-- Use the Specify Values for Template Parameters 
-- command (Ctrl-Shift-M) to fill in the parameter 
-- values below.
--
-- This block of comments will not be included in
-- the definition of the procedure.
-- ================================================
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Alther-Jones, Martin
-- Create date: May 5, 2026
-- Description:	This sproc checks in books that have been returned.
-- =============================================
ALTER PROCEDURE sp_CheckInBook
	-- Add the parameters for the stored procedure here
	@LoanID INT,
	@BookID INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	IF NOT EXISTS(SELECT * FROM dbo.Loans WHERE LoanID = @LoanID)
	BEGIN
		;THROW 50001,'No loan with this ID exists.', 1;
	END
	ELSE 
	IF (SELECT CheckinDate FROM dbo.Loans WHERE LoanID = @LoanID) IS NOT NULL
	BEGIN
		;THROW 50002, 'This book has already been checked in.', 1;
	END

	BEGIN TRY
		BEGIN TRANSACTION;

		UPDATE dbo.Loans
		SET CheckinDate = GETDATE()
		WHERE LoanID = @LoanID;

		UPDATE dbo.Books
		SET Status = 'Available'
		WHERE BookID = @BookID;
		
		COMMIT TRANSACTION;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0
			ROLLBACK TRANSACTION;
			;THROW;
	END CATCH

END
GO
