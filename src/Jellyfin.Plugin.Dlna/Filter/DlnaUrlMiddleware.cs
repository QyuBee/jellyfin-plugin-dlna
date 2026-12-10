using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Dlna.Filter;

/// <summary>
/// Restores the query string of DLNA stream requests sent by renderers that
/// percent-encode the <c>?</c> separator (for example SoftAtHome decoders, issue #25).
/// The decoded path then reads <c>stream.mkv?DeviceProfileId=...</c>: the part after
/// <c>?</c> is moved back into the query string.
/// </summary>
public class DlnaUrlMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<DlnaUrlMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="DlnaUrlMiddleware"/> class.
    /// </summary>
    /// <param name="next">The next delegate in the pipeline.</param>
    /// <param name="logger">The logger instance.</param>
    public DlnaUrlMiddleware(RequestDelegate next, ILogger<DlnaUrlMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Invokes the middleware.
    /// </summary>
    /// <param name="context">The http context.</param>
    /// <returns>A task representing the operation.</returns>
    public Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var request = context.Request;
        if ((request.Path.StartsWithSegments("/Dlna/Videos", StringComparison.OrdinalIgnoreCase)
                || request.Path.StartsWithSegments("/Dlna/Audio", StringComparison.OrdinalIgnoreCase))
            && request.Path.Value is { } path)
        {
            var normalized = path.Replace("%3f", "?", StringComparison.OrdinalIgnoreCase);
            var separator = normalized.IndexOf('?', StringComparison.Ordinal);
            if (separator >= 0)
            {
                var query = normalized[(separator + 1)..];
                if (request.QueryString.HasValue)
                {
                    query += "&" + request.QueryString.Value![1..];
                }

                _logger.LogDebug("Restored encoded query string of DLNA request {Path}", path);
                request.Path = new PathString(normalized[..separator]);
                request.QueryString = new QueryString("?" + query);
            }
        }

        return _next(context);
    }
}
