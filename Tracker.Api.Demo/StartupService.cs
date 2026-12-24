using Tracker.Api.Demo.Database;
using Tracker.Api.Demo.Database.Entities;
using Tracker.Core.Services.Contracts;

namespace Tracker.Api.Demo;

public class StartupService(IServiceScopeFactory scopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var scope = scopeFactory.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        if (!dbContext.Roles.Any())
        {
            var start = DateTime.UtcNow.AddYears(-25);
            var end = DateTime.UtcNow;
            var range = (end - start).TotalSeconds;

            var name = new string('*', 25);
            var desc = new string('*', 100);

            var roles = Enumerable.Range(0, 100_000).Select((c, i) =>
            {
                var randomSeconds = Random.Shared.NextDouble() * range;

                return new Role
                {
                    Id = Guid.CreateVersion7(),
                    Name = name,
                    Description = desc,
                    CreatedAt = start.AddSeconds(randomSeconds),
                    Status = (RoleStatus)Random.Shared.Next(0, 2),
                };
            });

            await dbContext.Roles.AddRangeAsync(roles);
            await dbContext.SaveChangesAsync(false);
        }

        var sourceProvider = scope.ServiceProvider.GetKeyedServices<ISourceProvider>(KeyedService.AnyKey);
        await sourceProvider.First().EnableTracking("roles");
    }
}
