using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;

namespace Jellyfin.Plugin.Dlna.Filter;

/// <summary>
/// Registers <see cref="DlnaUrlMiddleware"/> ahead of the Jellyfin pipeline, so that
/// the query string is restored before routing and model binding.
/// </summary>
public class DlnaStartupFilter : IStartupFilter
{
    /// <inheritdoc />
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
    {
        return builder =>
        {
            builder.UseMiddleware<DlnaUrlMiddleware>();
            next(builder);
        };
    }
}
