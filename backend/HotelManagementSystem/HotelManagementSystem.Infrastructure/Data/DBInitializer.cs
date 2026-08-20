using HotelManagementSystem.Domain.Entities;
using System.Security.Cryptography;
using System.Text;

namespace HotelManagementSystem.Infrastructure.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Check if database is empty before seeding
            if (!context.Users.Any())
            {
                var passwordBytes = SHA256.HashData(Encoding.UTF8.GetBytes("Admin@123"));
                var defaultUser = new User
                {
                    FullName = "Test Employee",
                    Email = "admin@hotel.com",
                    PasswordHash = Convert.ToBase64String(passwordBytes),
                    IsActive = true
                };

                context.Users.Add(defaultUser);
            }

            if (!context.Rooms.Any())
            {              
                var sampleRooms = new List<Room>
                {
                    new() { RoomNumber = "101", RoomType = "Single", PricePerNight = 150, IsAvailable = true },
                    new() { RoomNumber = "102", RoomType = "Double", PricePerNight = 250, IsAvailable = true },
                    new() { RoomNumber = "201", RoomType = "Suite", PricePerNight = 500, IsAvailable = true },
                    new() { RoomNumber = "202", RoomType = "Single", PricePerNight = 160, IsAvailable = true }
                };

                context.Rooms.AddRange(sampleRooms);
            }

            await context.SaveChangesAsync();
        }
    }
}
