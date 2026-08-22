using HotelManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Tests;

public static class TestDbContextFactory
{
    public static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }
}
