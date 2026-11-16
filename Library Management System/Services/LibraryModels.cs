using System.ComponentModel.DataAnnotations;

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

        public DashboardStatsModel(int? totalBooks, int? totalMembers, int? totalBorrowedBooks, decimal? totalFinesCollected, bool isLoaded, bool isLoading, double utilizationRate, string? mostPopularGenre)
        {
            TotalBooks = totalBooks;
            TotalMembers = totalMembers;
            TotalBorrowedBooks = totalBorrowedBooks;
            TotalFinesCollected = totalFinesCollected;
            this.isLoaded = isLoaded;
            this.isLoading = isLoading;
            UtilizationRate = utilizationRate;
            MostPopularGenre = mostPopularGenre;
        }
    }

    public class BookResultModel //This model is used to represent the result of a book search or listing
    {
        public int BookID { get; }
        public string Title { get; }
        public string AuthorName { get; }
        public string GenreName { get; }
        public string Status { get; }

        public BookResultModel(int bookID, string title, string authorName, string genreName, string status)
        {
            BookID = bookID;
            Title = title;
            AuthorName = authorName;
            GenreName = genreName;
            Status = status;
        }
    }

    public class BookProfileModel //This model is used to represent the profile of a book
    {
        public int BookID { get; }
        public string Title { get; }
        public string AuthorLastName { get; }
        public string AuthorFirstName { get; }
        public string GenreName { get; }
        public string Status { get; }

        public BookProfileModel(int bookID, string title, string authorLastName, string authorFirstName, string genreName, string status)
        {
            BookID = bookID;
            Title = title;
            AuthorLastName = authorLastName;
            AuthorFirstName = authorFirstName;
            GenreName = genreName;
            Status = status;
        }
    }

    public class MemberResultModel //This model is used to represent the result of a member search or listing
    {
        public string MemberNumber { get; }
        public string FullMemberName { get; }
        public string? BookTitle { get; }
        public string? AuthorName { get; }
        public DateTime? CheckInDate { get; }
        public DateTime? CheckOutDate { get; }
        public DateTime? DueDate { get; }
        public string LoanStatus { get; }

        public MemberResultModel(string memberNumber, string fullMemberName, string? bookTitle,
        string? authorName, DateTime? checkInDate, DateTime? checkOutDate, DateTime? dueDate, string loanStatus)
        {
            MemberNumber = memberNumber;
            FullMemberName = fullMemberName;
            BookTitle = bookTitle;
            AuthorName = authorName;
            CheckInDate = checkInDate;
            CheckOutDate = checkOutDate;
            DueDate = dueDate;
            LoanStatus = loanStatus;
        }
    }

    public class ManageResult //This model is used to represent whether a management operation succeeded or failed.
    {
        public bool Success { get; set;  }
        public string? ErrorMessage { get; set; }
        public string? MemberNumber { get; set; }
        public int? BookID { get; }
        public int? LoanID { get; }

        public ManageResult(bool success, string? errorMessage = null, string? memberNumber = null, int? bookID = null, int? loanID = null)
        {
            Success = success;
            ErrorMessage = errorMessage;
            MemberNumber = memberNumber;
            BookID = bookID;
            LoanID = loanID;
        }
    }

    public class BookLoanModel
    {
        public int LoanID { get; }
        public string MemberNumber { get; }
        public string FirstName { get; }
        public string LastName { get; }
        public string Email { get; }
        public DateTime? CheckoutDate { get; }
        public DateTime? DueDate { get; }
        public DateTime? CheckinDate { get; }

        public BookLoanModel(int loanID, string memberNumber, string firstName, string lastName, string email,
            DateTime? checkoutDate, DateTime? dueDate, DateTime? checkinDate)
        {
            LoanID = loanID;
            MemberNumber = memberNumber;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            CheckoutDate = checkoutDate;
            DueDate = dueDate;
            CheckinDate = checkinDate;
        }
    }

    public class UserAccountModel //This model is used to represent the profile of a member
    {
        public string MemberNumber { get; }
        public string FirstName { get; }
        public string LastName { get; }
        public string Email { get; }
        public string? PasswordHash { get; }
        public int RoleID { get; }
        public bool IsActive { get; set; }

        public UserAccountModel(string memberNumber, string firstName, string lastName, string email, string? passwordHash, int roleID, bool isActive)
        {
            MemberNumber = memberNumber;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PasswordHash = passwordHash;
            RoleID = roleID;
            IsActive = isActive;
        }
    }

    public class MemberLoanModel
    {
        public int LoanID { get; }
        public int BookID { get; }
        public string MemberNumber { get; }
        public string FirstName { get; }
        public string LastName { get; }
        public string Email { get; }
        public string Title { get; }
        public string Author { get; }
        public DateTime? CheckoutDate { get; }
        public DateTime? DueDate { get; }
        public DateTime? CheckinDate { get; }

        public MemberLoanModel(int loanID, int bookID, string memberNumber, string firstName, string lastName, string email,
            string title, string author, DateTime? checkoutDate, DateTime? dueDate, DateTime? checkinDate)
        {
            LoanID = loanID;
            BookID = bookID;
            MemberNumber = memberNumber;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Title = title;
            Author = author;
            CheckoutDate = checkoutDate;
            DueDate = dueDate;
            CheckinDate = checkinDate;
        }
    }

    public class LoginModel //This model is used to represent the login credentials of a user
    {
        [Required(ErrorMessage = "Please enter your email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your password")]
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterModel //This model is used for new member registration
    {
        [Required(ErrorMessage = "Please enter a first name")]
        [StringLength(25, ErrorMessage = "Your first name cannot be more than 25 characters")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a last name")]
        [StringLength(25, ErrorMessage = "Your last name cannot be more than 25 characters")]
        public string LastName { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "You must enter a valid email address.")]
        [Required(ErrorMessage = "Please enter an email")]
        [StringLength(100, ErrorMessage = "Your email cannot be more than 100 characters")] 
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a password")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Your password must be between 8 and 100 characters.")]
        public string Password { get; set; } = string.Empty;

        [Compare(nameof(Password), ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}