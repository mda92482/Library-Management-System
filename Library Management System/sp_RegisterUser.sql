USE [Library]
GO

/****** Object:  StoredProcedure [dbo].[sp_RegisterUser]    Script Date: 11/16/2026 5:21:43 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		Alther-Jones, Martin
-- Create date: 02-04-2026
-- Description:	This is where new library members are added to the database.
-- =============================================
CREATE PROCEDURE [dbo].[sp_RegisterUser]
	-- Add the parameters for the stored procedure here
	@LastName NVARCHAR(25),
	@FirstName NVARCHAR(25),
	@Email NVARCHAR(100),
	@PasswordHash NVARCHAR(255),
	@NewMemberNumber NVARCHAR(20) OUTPUT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	DECLARE @MostRecentNumber AS INT = ISNULL(
											  (SELECT TOP 1 CAST(SUBSTRING(MemberNumber, CHARINDEX('-', MemberNumber) + 1, LEN(MemberNumber) - 4) AS INT) 
												FROM dbo.Users WITH (UPDLOCK, HOLDLOCK) 
												ORDER BY MemberNumber DESC)
										, 10000) + 1

	BEGIN TRY
		DECLARE @CandidateNumber AS NVARCHAR(20) = 'LIB-' + CAST(@MostRecentNumber AS NVARCHAR(16))		
		INSERT INTO dbo.Users (LastName, FirstName, Email, MemberNumber, PasswordHash) VALUES(@LastName, @FirstName, @Email, @CandidateNumber, @PasswordHash)
		SET @NewMemberNumber = @CandidateNumber
	END TRY
	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(4000);

		IF ERROR_NUMBER() IN (2601, 2627)
		BEGIN
			SET @ErrorMessage = 'A user with this email address already exists in the library system.';
			THROW 50001, @ErrorMessage, 1;
		END
		ELSE
		BEGIN
			SET @ErrorMessage = 'An unknown database error occurred: ' + ERROR_MESSAGE();
			THROW 50001, @ErrorMessage, 1;
		END        
	END CATCH
END
GO


