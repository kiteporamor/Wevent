using Wevent.DataAccess.Context;
using Wevent.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Wevent.DataAccess.Tests.Repositories;

public class NotificationRepositoryFixture : IDisposable
{
    public ILogger<NotificationRepository> Logger { get; }

    public NotificationRepositoryFixture()
    {
        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        Logger = loggerFactory.CreateLogger<NotificationRepository>();
    }

    public void Dispose()
    {
    }

    public async Task<WeventDbContext> CreateContextAsync()
    {
        var options = new DbContextOptionsBuilder<WeventDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new WeventDbContext(options);
        await context.Database.EnsureCreatedAsync();
        return context;
    }
}