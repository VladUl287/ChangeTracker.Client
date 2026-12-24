using Tracker.AspNet.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Tracker.AspNet.Attributes;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public class TrackAttribute(
    string[]? tables = null,
    string? providerId = null,
    string? cacheControl = null) : TrackAttributeBase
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
                ProviderId = providerId ?? options.ProviderId,
                Tables = tables ?? options.Tables,
                CacheControl = cacheControl ?? options.CacheControl,
            };
            return _actionOptions;
        }
    }
}