using CyberTask.API.Data;
using Microsoft.EntityFrameworkCore;

namespace CyberTask.Tests.Helpers;

public static class DbContextFactory
{
    public static AppDbContext Create(string dbName = "")
    {
        var name = string.IsNullOrEmpty(dbName) ? Guid.NewGuid().ToString() : dbName;
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(name)
            .Options;
        return new AppDbContext(options);
    }
}
