namespace Library_Management_System.Services
{
    public class DashboardStatsModel
    {
        public int? TotalBooks { get; set; }
        public int? TotalMembers { get; set; }
        public int? TotalBorrowedBooks { get; set; }
        public decimal? TotalFinesCollected { get; set; }
        public bool isLoaded { get; set; }
        public bool isLoading { get; set; }
        public double UtilizationRate { get; set; }
        public string? MostPopularGenre { get; set; }
    }

    public class BookResultModel //This model is used to represent the result of a book search or listing
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string AuthorName { get; set; }
        public string GenreName { get; set; }
        public string Status { get; set; }
    }

    public class BookProfileModel //This model is used to represent the profile of a book
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string AuthorLastName { get; set; }
        public string AuthorFirstName { get; set; }
        public string GenreName { get; set; }
        public string Status { get; set; }
    }

    public class MemberResultModel //This model is used to represent the result of a member search or listing
    {
        public string MemberNumber { get; set; }
        public string FullMemberName { get; set; }
        public string? BookTitle { get; set; }
        public string? AuthorName { get; set; }
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string LoanStatus { get; set; }
    }

    public class ManageResult //This model is used to represent whether a management operation succeeded or failed.
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public string? MemberNumber { get; set; }
        public int? BookID { get; set; }
        public int? LoanID { get; set; }
    }

    public class BookLoanModel
    {
        public int LoanID { get; set; }
        public string MemberNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateTime? CheckoutDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? CheckinDate { get; set; }
    }

    public class MemberProfileModel //This model is used to represent the profile of a member
    {
        public string MemberNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
    }

    public class MemberLoanModel
    {
        public int LoanID { get; set; }
        public int BookID { get; set; }
        public string MemberNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public DateTime? CheckoutDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? CheckinDate { get; set; }
    }
}