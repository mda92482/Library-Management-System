using Microsoft.AspNetCore.Identity;

namespace Library_Management_System.Services
{
    public class AuthService
    {
        private readonly PasswordHasher<UserAccountModel> hasher;

        public AuthService()
        {
            hasher = new PasswordHasher<UserAccountModel>();
        }

        public string HashPassword(UserAccountModel user, string password)
        {
            return hasher.HashPassword(user, password);
        }
        public PasswordVerificationResult VerifyPassword(UserAccountModel user, string hashedPassword, string providedPassword)
        {
            return hasher.VerifyHashedPassword(user, hashedPassword, providedPassword);
        }
    }
}
