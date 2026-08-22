using HotelManagementSystem.Application.Features.Rooms.Queries;
using HotelManagementSystem.Domain.Entities;
using Xunit;

namespace HotelManagementSystem.Tests;

public class AvailabilityTests
{
    [Fact]
    public async Task Availability_excludes_room_with_overlapping_confirmed_reservation()
    {
        await using var context = TestDbContextFactory.CreateContext();
        var room = new Room
        {
            RoomNumber = "101",
            RoomType = "Single",
            PricePerNight = 150,
            IsAvailable = true,
        };
        context.Rooms.Add(room);
        await context.SaveChangesAsync();
        context.Reservations.Add(new Reservation
        {
            RoomId = room.Id,
            GuestName = "Confirmed guest",
            CheckInDate = new DateTime(2030, 1, 10),
            CheckOutDate = new DateTime(2030, 1, 12),
            Status = "Confirmed",
            TotalAmount = 300,
            CreatedByUserId = 1,
        });
        await context.SaveChangesAsync();

        var handler = new GetAvailableRoomsQueryHandler(context);
        var result = await handler.Handle(new GetAvailableRoomsQuery
        {
            From = new DateTime(2030, 1, 11),
            To = new DateTime(2030, 1, 13),
        }, CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public async Task Availability_includes_room_when_previous_reservation_is_cancelled()
    {
        await using var context = TestDbContextFactory.CreateContext();
        var room = new Room
        {
            RoomNumber = "102",
            RoomType = "Double",
            PricePerNight = 250,
            IsAvailable = true,
        };
        context.Rooms.Add(room);
        await context.SaveChangesAsync();
        context.Reservations.Add(new Reservation
        {
            RoomId = room.Id,
            GuestName = "Cancelled guest",
            CheckInDate = new DateTime(2030, 1, 10),
            CheckOutDate = new DateTime(2030, 1, 12),
            Status = "Cancelled",
            TotalAmount = 500,
            CreatedByUserId = 1,
        });
        await context.SaveChangesAsync();

        var handler = new GetAvailableRoomsQueryHandler(context);
        var result = await handler.Handle(new GetAvailableRoomsQuery
        {
            From = new DateTime(2030, 1, 11),
            To = new DateTime(2030, 1, 13),
        }, CancellationToken.None);

        Assert.Single(result);
        Assert.Equal("102", result[0].RoomNumber);
    }

    [Fact]
    public async Task Availability_allows_checkout_and_next_checkin_on_same_date()
    {
        await using var context = TestDbContextFactory.CreateContext();
        var room = new Room
        {
            RoomNumber = "103",
            RoomType = "Suite",
            PricePerNight = 500,
            IsAvailable = true,
        };
        context.Rooms.Add(room);
        await context.SaveChangesAsync();
        context.Reservations.Add(new Reservation
        {
            RoomId = room.Id,
            GuestName = "Previous guest",
            CheckInDate = new DateTime(2030, 1, 10),
            CheckOutDate = new DateTime(2030, 1, 12),
            Status = "Confirmed",
            TotalAmount = 1000,
            CreatedByUserId = 1,
        });
        await context.SaveChangesAsync();

        var handler = new GetAvailableRoomsQueryHandler(context);
        var result = await handler.Handle(new GetAvailableRoomsQuery
        {
            From = new DateTime(2030, 1, 12),
            To = new DateTime(2030, 1, 14),
        }, CancellationToken.None);

        Assert.Single(result);
    }
}
