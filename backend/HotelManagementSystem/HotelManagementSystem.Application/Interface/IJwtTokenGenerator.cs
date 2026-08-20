namespace HotelManagementSystem.Application.Interface
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(int userId, string fullName, string email);
    }
}
