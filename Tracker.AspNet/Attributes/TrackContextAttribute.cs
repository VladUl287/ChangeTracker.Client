using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tracker.AspNet.Models;
using Tracker.Core.Services.Contracts;

namespace Tracker.AspNet.Attributes;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class TrackAttribute<TContext>(
    string[]? tables = null,
    Type[]? entities = null,
    string? providerId = null,
    string? cacheControl = null) : TrackAttributeBase where TContext : DbContext
{
    protected private TrackOptionsSnapshot? _actionOptions;

#if NET9_0_OR_GREATER
    protected private readonly Lock _lock = new();
#else
    protected private readonly object _lock = new();
#endif

    public override TrackOptionsSnapshot GetOptions(HttpContext ctx)
    {
        if (_actionOptions is not null)
            return _actionOptions;

        lock (_lock)
        {
            if (_actionOptions is not null)
                return _actionOptions;

            var scopeFactory = ctx.RequestServices.GetRequiredService<IServiceScopeFactory>();

            using var scope = scopeFactory.CreateScope();
            var options = scope.ServiceProvider.GetRequiredService<TrackOptionsSnapshot>();

            _actionOptions = options with
            {
                CacheControl = cacheControl ?? options.CacheControl,
                Tables = ResolveTables(scope.ServiceProvider, tables, entities, options),
                ProviderId = providerId ?? typeof(TContext).FullName ?? options.ProviderId,
            };

            return _actionOptions;
        }
    }

    private static string[] ResolveTables(
        IServiceProvider services, IReadOnlyList<string>? tables, IReadOnlyList<Type>? entities, TrackOptionsSnapshot options)
    {
        var tablesNames = new HashSet<string>(tables ?? []);

        if (entities is { Count: > 0 })
        {
            var dbContext = services.GetRequiredService<TContext>();
            var tableNameResolver = services.GetRequiredService<ITableNameResolver>();
            foreach (var tableName in tableNameResolver.GetTablesNames(dbContext, entities))
                tablesNames.Add(tableName);
        }

        if (tables is null && entities is null)
        {
            foreach (var tableName in options.Tables)
                tablesNames.Add(tableName);
        }

        return [.. tablesNames];
    }
}
