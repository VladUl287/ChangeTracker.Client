using Microsoft.EntityFrameworkCore;
using Tracker.Api.Demo;
using Tracker.Api.Demo.Database;
using Tracker.AspNet.Extensions;
using Tracker.Npgsql.Extensions;

var builder = WebApplication.CreateBuilder(args);
{
    builder.Services.AddControllers();

    builder.Services
        .AddTracker()
        .AddNpgsqlProvider<DatabaseContext>();

    builder.Services.AddHostedService<StartupService>();

    builder.Services.AddDbContext<DatabaseContext>(options =>
    {
        options
            .UseNpgsql("Host=localhost;Port=5432;Database=main;Username=postgres;Password=postgres")
            //.EnableSensitiveDataLogging()
            .EnableDetailedErrors()
            ;
    });
}

var app = builder.Build();
{
    app.MapControllers();
}

app.Run();
