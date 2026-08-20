//using HotelManagementSystem.Application.Interface;
//using System.Security.Cryptography;
//using System.Text;

//namespace HotelManagementSystem.Infrastructure.Services
//{
//    public class PasswordHasher : IPasswordHasher
//    {
//        public string HashPassword(string password)
//        {
//            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
//            return Convert.ToBase64String(bytes);
//        }

//        public bool VerifyPassword(string password, string hashedPassword)
//        {
//            return HashPassword(password) == hashedPassword;
//        }
//    }
//}
