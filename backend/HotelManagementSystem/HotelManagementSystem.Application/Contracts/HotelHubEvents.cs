using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace HotelManagementSystem.Application.Contracts;

[Authorize]
public sealed class HotelHub : Hub
{
}

public static class HotelHubEvents
{
    public const string RoomCreated = "RoomCreated";
    public const string RoomUpdated = "RoomUpdated";
    public const string RoomDeleted = "RoomDeleted";
    public const string ReservationCreated = "ReservationCreated";
    public const string ReservationCancelled = "ReservationCancelled";
}

public sealed record RoomChangedEvent(int RoomId, int UserId);

public sealed record ReservationChangedEvent(int ReservationId, int RoomId, int UserId);
