using HotelManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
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
                await context.SaveChangesAsync();
            }

            if (!context.Reservations.Any())
            {
                var user = await context.Users.FirstAsync();
                var rooms = await context.Rooms.OrderBy(room => room.RoomNumber).Take(2).ToListAsync();
                var checkIn = DateTime.UtcNow.Date.AddDays(1);

                context.Reservations.AddRange(
                    new Reservation
                    {
                        RoomId = rooms[0].Id,
                        GuestName = "Demo Guest",
                        CheckInDate = checkIn,
                        CheckOutDate = checkIn.AddDays(2),
                        TotalAmount = rooms[0].PricePerNight * 2,
                        Status = "Confirmed",
                        CreatedByUserId = user.Id
                    },
                    new Reservation
                    {
                        RoomId = rooms[1].Id,
                        GuestName = "Sample Guest",
                        CheckInDate = checkIn.AddDays(3),
                        CheckOutDate = checkIn.AddDays(5),
                        TotalAmount = rooms[1].PricePerNight * 2,
                        Status = "Confirmed",
                        CreatedByUserId = user.Id
                    });
            }

            await context.SaveChangesAsync();
        }
    }
}
