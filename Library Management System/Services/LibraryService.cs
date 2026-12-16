using Microsoft.Data.SqlClient;
using System.Data;

namespace Library_Management_System.Services
{
    //The "Brains" Of The Whole Application.
    public class LibraryService
    {

        // This class is responsible for all interactions with the database. It contains methods to fetch dashboard stats, search for members and books, and manage users and loans. It uses ADO.NET to execute stored procedures in the SQL Server database and returns the results if applicable.
        private DashboardStatsModel stats = new DashboardStatsModel(null, null, null, null, false, false, 0, null);
        private DateTime lastFetchTime = DateTime.Now;
        private bool statsPopulated = false;
        private readonly string _connectionString;
        private const int MaxConnectAttempts = 6;
        private const int RetryDelaySeconds = 10;
        private static readonly int[] transientErrors = { 40197, 40501, 40613, 49918, 49919, 49920, 10928, 10929 };

        //The constructor for the class.
        public LibraryService(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("LibraryDb")!;
        }

        //This opens a SQL connection to the database and returns it. It attempts to connect up to a maximum number of times, with a delay between each attempt. If it fails to connect after the maximum attempts, it throws an exception.
        private async Task<SqlConnection> OpenSqlConnectionAsync()
        {
            for(int attempt = 1; attempt <= MaxConnectAttempts; attempt++)
            {
                var connection = new SqlConnection(_connectionString);

                try
                {
                    
                    await connection.OpenAsync();
                    return connection;
                }
                catch (SqlException ex) when (IsTransient(ex.Number))
                {
                    connection.Dispose();
                    Console.WriteLine($"Attempt {attempt} of {MaxConnectAttempts} failed to connect to the database: {ex.Message}");
                    if (attempt == MaxConnectAttempts)
                    {
                        throw; // Rethrow the exception if max attempts reached
                    }
                    await Task.Delay(TimeSpan.FromSeconds(RetryDelaySeconds));
                }                
                catch 
                { 
                    connection.Dispose(); 
                    throw; 
                }

            }
            
            throw new InvalidOperationException("Failed to connect to the database after multiple attempts."); // This line should never be reached due to the throw above, but is required to satisfy the compiler.
        }

        private static bool IsTransient(int errorNumber)
        {
            return transientErrors.Contains(errorNumber);
        }

        //This method fetches the dashboard stats from the database by executing the stored procedure "dbo.sp_LibraryExecutiveDashboard". It checks if the stats were fetched within the last minute and returns the cached stats if they were. Otherwise, it fetches new stats from the database, calculates the utilization rate, and returns the updated stats.
        public async Task<DashboardStatsModel> GetDashboardStatsAsync()
        {
            if (DateTime.Now - lastFetchTime < TimeSpan.FromMinutes(1) && statsPopulated)
            {
                return stats;
            }

            try
            {
                using (SqlConnection con = await OpenSqlConnectionAsync())
                {
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.CommandText = "dbo.sp_LibraryExecutiveDashboard";

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                stats.TotalBooks = (reader.FieldCount > 0 && !reader.IsDBNull(0)) ? reader.GetInt32(0) : null;
                                stats.TotalMembers = (reader.FieldCount > 1 && !reader.IsDBNull(1)) ? reader.GetInt32(1) : null;
                                stats.TotalBorrowedBooks = (reader.FieldCount > 2 && !reader.IsDBNull(2)) ? reader.GetInt32(2) : null;
                            }


                            await reader.NextResultAsync();

                            while (await reader.ReadAsync())
                            {
                                stats.TotalFinesCollected = (reader.FieldCount > 0 && !reader.IsDBNull(0)) ? reader.GetDecimal(0) : null;
                            }

                            await reader.NextResultAsync();

                            while (await reader.ReadAsync())
                            {
                                stats.MostPopularGenre = (reader.FieldCount > 0 && !reader.IsDBNull(0)) ? reader.GetString(reader.GetOrdinal("Most Popular Genre")) : null;
                            }
                        }
                    }
                }

                if (stats.TotalBooks > 0) //This is where we calculate the utilization rate and plug it into our progress bar.
                {
                    stats.UtilizationRate = stats.TotalBorrowedBooks.HasValue && stats.TotalBorrowedBooks.Value > 0
                        ? (double)(stats.TotalBorrowedBooks.Value) / stats.TotalBooks.Value * 100
                        : 0;
                }

                statsPopulated = true;
                stats.isLoaded = true;
                lastFetchTime = DateTime.Now;

                return stats;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while fetching dashboard stats: {ex.Message}");
                return stats;
            }
        }

        //This method searches for members in the database by executing the stored procedure "dbo.sp_SearchMembers". It takes the last name and first name as parameters, executes the stored procedure, and returns a list of MemberResultModel objects containing the search results. If an error occurs, it logs the error and returns an empty list.
        public async Task<List<MemberResultModel>> SearchMembersAsync(string lastName, string firstName, int pageNumber, int pageSize)
        {
            List<MemberResultModel> searchResults = new List<MemberResultModel>();

            try
            {
                using (SqlConnection con = await OpenSqlConnectionAsync())
                {
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.CommandText = "dbo.sp_SearchMembers";
                        cmd.Parameters.AddWithValue("@LastName", lastName);
                        cmd.Parameters.AddWithValue("@FirstName", firstName);
                        cmd.Parameters.AddWithValue("@PageNumber", pageNumber); // Example of pagination parameter
                        cmd.Parameters.AddWithValue("@PageSize", pageSize); // Example of pagination parameter

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                searchResults.Add(new MemberResultModel(
                                    reader.GetString(reader.GetOrdinal("Member ID")),
                                    reader.GetString(reader.GetOrdinal("Full Member Name")),
                                    reader.IsDBNull(reader.GetOrdinal("Book Title")) ? null : reader.GetString(reader.GetOrdinal("Book Title")),
                                    reader.IsDBNull(reader.GetOrdinal("Author Name")) ? null : reader.GetString(reader.GetOrdinal("Author Name")),
                                    reader.IsDBNull(reader.GetOrdinal("Check-in Date")) ? null : reader.GetDateTime(reader.GetOrdinal("Check-in Date")),
                                    reader.IsDBNull(reader.GetOrdinal("Check-out Date")) ? null : reader.GetDateTime(reader.GetOrdinal("Check-out Date")),
                                    reader.IsDBNull(reader.GetOrdinal("Due Date")) ? null : reader.GetDateTime(reader.GetOrdinal("Due Date")),
                                    reader.GetString(reader.GetOrdinal("Loan Status"))
                                ));
                            }
                        }
                    }
                }

                return searchResults;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while getting the member search results: {ex.Message}");
                return searchResults;
            }
        }

        //This method searches for books in the database by executing the stored procedure "dbo.sp_SearchBookMasterList". It takes the title, author last name, and genre as parameters, executes the stored procedure, and returns a list of BookResultModel objects containing the search results. If an error occurs, it logs the error and returns an empty list.
        public async Task<List<BookResultModel>> SearchBooksAsync(string title, string authorLastName, string genre, int currentPage, int pageSize)
        {
            List<BookResultModel> searchResults = new List<BookResultModel>();

            try
            {
                using (SqlConnection con = await OpenSqlConnectionAsync())
                {
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.CommandText = "dbo.sp_SearchBookMasterList"; // Name of your stored procedure
                        cmd.Parameters.AddWithValue("@Title", title);
                        cmd.Parameters.AddWithValue("@AuthorLastName", authorLastName);
                        cmd.Parameters.AddWithValue("@GenreName", genre); // Add parameters as needed
                        cmd.Parameters.AddWithValue("@PageNumber", currentPage); // Example of pagination parameter
                        cmd.Parameters.AddWithValue("@PageSize", pageSize); // Example of pagination parameter

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                searchResults.Add(new BookResultModel(
                                    reader.GetInt32(reader.GetOrdinal("BookID")),
                                    reader.GetString(reader.GetOrdinal("Title")),
                                    reader.GetString(reader.GetOrdinal("AuthorName")),
                                    reader.GetString(reader.GetOrdinal("GenreName")),
                                    reader.GetString(reader.GetOrdinal("Status"))
                                ));
                            }
                        }
                    }
                }

                return searchResults;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while getting the book search results: {ex.Message}");
                return searchResults;
            }
        }

        public async Task<BookProfileModel?> GetBookProfileAsync(int BookID)
        {
            BookProfileModel? profile = null;

            try
            {
                using (SqlConnection con = await OpenSqlConnectionAsync())
                {
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.CommandText = "dbo.sp_GetBookProfile"; // Name of your stored procedure
                        cmd.Parameters.AddWithValue("@BookID", BookID);

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                profile = new BookProfileModel(
                                    reader.GetInt32(reader.GetOrdinal("BookID")),
                                    reader.GetString(reader.GetOrdinal("Title")),
                                    reader.GetString(reader.GetOrdinal("LastName")),
                                    reader.GetString(reader.GetOrdinal("FirstName")),
                                    reader.GetString(reader.GetOrdinal("GenreName")),
                                    reader.GetString(reader.GetOrdinal("Status"))
                                );
                            }
                        }
                    }
                }

                return profile;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while getting the book search results: {ex.Message}");
                return profile;
            }
        }

        public async Task<UserAccountModel?> GetMemberProfileAsync(string MemberNumber)
        {
            UserAccountModel? profile = null;

            try
            {
                using (SqlConnection con = await OpenSqlConnectionAsync())
                {
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.CommandText = "dbo.sp_GetMemberProfile"; // Name of your stored procedure
                        cmd.Parameters.AddWithValue("@MemberNumber", MemberNumber);

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                profile = new UserAccountModel(
                                    reader.GetString(reader.GetOrdinal("MemberNumber")),
                                    reader.GetString(reader.GetOrdinal("FirstName")),
                                    reader.GetString(reader.GetOrdinal("LastName")),
                                    reader.GetString(reader.GetOrdinal("Email")),
                                    reader.IsDBNull(reader.GetOrdinal("PasswordHash")) ? null : reader.GetString(reader.GetOrdinal("PasswordHash")),
                                    reader.GetInt32(reader.GetOrdinal("RoleID")),
                                    reader.GetBoolean(reader.GetOrdinal("IsActive"))
                                );
                            }
                        }
                    }
                }

                return profile;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while getting the member profile: {ex.Message}");
                return profile;
            }
        }

        public async Task<List<BookLoanModel>> GetBookLoansAsync(int BookID)
        {
            List<BookLoanModel> loans = new List<BookLoanModel>();

            try
            {
                using (SqlConnection con = await OpenSqlConnectionAsync())
                {
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.CommandText = "dbo.sp_GetBookLoanHistory"; // Name of your stored procedure
                        cmd.Parameters.AddWithValue("@BookID", BookID);

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                loans.Add(new BookLoanModel(
                                    reader.GetInt32(reader.GetOrdinal("LoanID")),
                                    reader.GetString(reader.GetOrdinal("MemberNumber")),
                                    reader.GetString(reader.GetOrdinal("FirstName")),
                                    reader.GetString(reader.GetOrdinal("LastName")),
                                    reader.GetString(reader.GetOrdinal("Email")),
                                    reader.IsDBNull(reader.GetOrdinal("CheckoutDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CheckoutDate")),
                                    reader.IsDBNull(reader.GetOrdinal("DueDate")) ? null : reader.GetDateTime(reader.GetOrdinal("DueDate")),
                                    reader.IsDBNull(reader.GetOrdinal("CheckinDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CheckinDate")))
                                );
                            }
                        }
                    }
                }
                return loans;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while getting the book loans: {ex.Message}");
                return loans;
            }
        }

        public async Task<List<MemberLoanModel>> GetMemberLoansAsync(string MemberNumber)
        {
            List<MemberLoanModel> loans = new List<MemberLoanModel>();

            try
            {
                using (SqlConnection con = await OpenSqlConnectionAsync())
                {
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.CommandText = "dbo.sp_GetMemberLoanHistory"; // Name of your stored procedure
                        cmd.Parameters.AddWithValue("@MemberNumber", MemberNumber);

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                loans.Add(new MemberLoanModel(
                                    reader.GetInt32(reader.GetOrdinal("LoanID")),
                                    reader.GetInt32(reader.GetOrdinal("BookID")),
                                    reader.GetString(reader.GetOrdinal("MemberNumber")),
                                    reader.GetString(reader.GetOrdinal("FirstName")),
                                    reader.GetString(reader.GetOrdinal("LastName")),
                                    reader.GetString(reader.GetOrdinal("Email")),
                                    reader.IsDBNull(reader.GetOrdinal("Title")) ? string.Empty : reader.GetString(reader.GetOrdinal("Title")),
                                    reader.IsDBNull(reader.GetOrdinal("Author")) ? string.Empty : reader.GetString(reader.GetOrdinal("Author")),
                                    reader.IsDBNull(reader.GetOrdinal("CheckoutDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CheckoutDate")),
                                    reader.IsDBNull(reader.GetOrdinal("DueDate")) ? null : reader.GetDateTime(reader.GetOrdinal("DueDate")),
                                    reader.IsDBNull(reader.GetOrdinal("CheckinDate")) ? null : reader.GetDateTime(reader.GetOrdinal("CheckinDate"))
                                ));
                            }
                        }
                    }
                }
                return loans;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while getting the book loans: {ex.Message}");
                return loans;
            }
        }

        //This method adds a new user to the database by executing the stored procedure "dbo.sp_AddNewUser". It takes the last name, first name, and email as parameters, executes the stored procedure, and returns a ManageResult object containing the success status and any error messages. If the operation is successful, it also retrieves the new member number from the database and includes it in the result.
        public async Task<ManageResult> AddNewUserAsync(string lastName, string firstName, string email)
        {
            ManageResult result = new ManageResult(false);

            try
            {
                using (SqlConnection con = await OpenSqlConnectionAsync())
                {
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.CommandText = "dbo.sp_AddNewUser"; // Name of your stored procedure
                        cmd.Parameters.AddWithValue("@LastName", lastName);
                        cmd.Parameters.AddWithValue("@FirstName", firstName);
                        cmd.Parameters.AddWithValue("@Email", email); // Add parameters as needed

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                result.MemberNumber = reader.GetString(reader.GetOrdinal("NewMemberNumber"));
                            }
                        }

                        result.Success = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while adding a user: {ex.Message}");

                result.ErrorMessage = ex.Message;
                result.Success = false;
            }

            return result;
        }

        //This method adds a new loan to the database by executing the stored procedure "dbo.sp_AddNewLoan". It takes the user last name, user first name, user email, book title, author last name, author first name, and genre as parameters, executes the stored procedure, and returns a ManageResult object containing the success status and any error messages. If an error occurs, it logs the error and returns a ManageResult object with the success status set to false and the error message included.
        public async Task<ManageResult> AddNewLoanAsync(string userLastName, string userFirstName, string userEmail, string bookTitle, string authorLastName, string authorFirstName, string genre)
        {
            ManageResult result = new ManageResult(false);

            try
            {
                using (SqlConnection con = await OpenSqlConnectionAsync())
                {
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.CommandText = "dbo.sp_AddNewLoan"; // Name of your stored procedure
                        cmd.Parameters.AddWithValue("@UserLastName", userLastName);
                        cmd.Parameters.AddWithValue("@UserFirstName", userFirstName);
                        cmd.Parameters.AddWithValue("@UserEmail", userEmail);
                        cmd.Parameters.AddWithValue("@BookTitle", bookTitle);
                        cmd.Parameters.AddWithValue("@AuthorLastName", authorLastName);
                        cmd.Parameters.AddWithValue("@AuthorFirstName", authorFirstName);
                        cmd.Parameters.AddWithValue("@Genre", genre);

                        await cmd.ExecuteNonQueryAsync();

                        result.Success = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while adding a new loan: {ex.Message}");
                result.ErrorMessage = ex.Message;
                result.Success = false;
            }

            return result;
        }

        //This method removes a user from database by executing the stored procedure "dbo.sp_RemoveUser". It takes the last name, first name, and email as parameters, executes the stored procedure, and returns a ManageResult object containing the success status and any error messages.
        public async Task<ManageResult> RemoveUserAsync(string lastName, string firstName, string email)
        {
            ManageResult result = new ManageResult(false);

            try
            {
                using (SqlConnection con = await OpenSqlConnectionAsync())
                {
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.CommandText = "dbo.sp_RemoveUser"; // Name of your stored procedure
                        cmd.Parameters.AddWithValue("@LastName", lastName);
                        cmd.Parameters.AddWithValue("@FirstName", firstName);
                        cmd.Parameters.AddWithValue("@Email", email); // Add parameters as needed

                        await cmd.ExecuteNonQueryAsync();

                        result.Success = true;

                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while removing user: {ex.Message}");
                result.ErrorMessage = ex.Message;
                result.Success = false;
            }

            return result;
        }

        //This method checks in a book by executing the stored procedure "dbo.sp_CheckInBook". It takes the book ID as a parameter, executes the stored procedure, and returns a ManageResult object containing the success status and any error messages. If an error occurs, it logs the error and returns a ManageResult object with the success status set to false and the error message included.
        public async Task<ManageResult> CheckInBookAsync(int bookID, int loanID)
        {
            ManageResult result = new ManageResult(false);

            try
            {
                using (SqlConnection con = await OpenSqlConnectionAsync())
                {
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.CommandText = "dbo.sp_CheckInBook"; // Name of your stored procedure
                        cmd.Parameters.AddWithValue("@LoanID", loanID);
                        cmd.Parameters.AddWithValue("@BookID", bookID); // Add parameters as needed

                        await cmd.ExecuteNonQueryAsync();

                        result.Success = true;

                    }
                }
            }
            catch (SqlException ex)
            {
                result.ErrorMessage = ex.Message;
                result.Success = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while checking in the book: {ex.Message}");
                result.ErrorMessage = ex.Message;
                result.Success = false;
            }

            return result;
        }

        public async Task<UserAccountModel?> GetUserAccountByEmailAsync(string email)
        {
            UserAccountModel? userAccount = null;

            try
            {
                using (SqlConnection con = await OpenSqlConnectionAsync())
                {
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.CommandText = "dbo.sp_GetUserAccountByEmail"; // Name of your stored procedure
                        cmd.Parameters.AddWithValue("@Email", email);

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                userAccount = new UserAccountModel(
                                    reader.GetString(reader.GetOrdinal("MemberNumber")),
                                    reader.GetString(reader.GetOrdinal("FirstName")),
                                    reader.GetString(reader.GetOrdinal("LastName")),
                                    reader.GetString(reader.GetOrdinal("Email")),
                                    reader.IsDBNull(reader.GetOrdinal("PasswordHash")) ? null : reader.GetString(reader.GetOrdinal("PasswordHash")),
                                    reader.GetInt32(reader.GetOrdinal("RoleID")),
                                    reader.GetBoolean(reader.GetOrdinal("IsActive"))
                                );
                            }
                        }
                    }
                }
                return userAccount;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while getting the user account by email: {ex.Message}");
                return null;
            }
        }

        public async Task<ManageResult> RegisterUserAsync(string lastName, string firstName, string email, string passwordHash)
        {
            ManageResult result = new ManageResult(false);
            try
            {
                using (SqlConnection con = await OpenSqlConnectionAsync())
                {
                    using (SqlCommand cmd = con.CreateCommand())
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.CommandText = "dbo.sp_RegisterUser"; // Name of your stored procedure

                        var outputParameter = new SqlParameter()
                        {
                            ParameterName = "@NewMemberNumber",
                            SqlDbType = System.Data.SqlDbType.NVarChar,
                            Size = 20,
                            Direction = ParameterDirection.Output
                        };

                        cmd.Parameters.Add(outputParameter);

                        cmd.Parameters.AddWithValue("@FirstName", firstName);
                        cmd.Parameters.AddWithValue("@LastName", lastName);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);

                        await cmd.ExecuteNonQueryAsync();

                        result.MemberNumber = cmd.Parameters["@NewMemberNumber"].Value as string;
                        result.Success = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"We couldn’t create your account.");
                result.ErrorMessage = ex.Message;
                result.Success = false;
            }

            return result;
        }
    }
}