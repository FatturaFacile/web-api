// <copyright file="RealtimeOriginMiddleware.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Hosting;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Realtime;

/// <summary>
/// Rejects cross-site connections to the realtime hub.
/// </summary>
/// <remarks>
/// The WebSocket upgrade is a GET, so CsrfProtectionMiddleware (unsafe methods only) never validates it, and a browser
/// cannot add the X-XSRF-TOKEN header to it. A hostile page could therefore open a socket with the user's cookie
/// (cross-site WebSocket hijacking). Browsers always send the Origin header on that handshake, so the hub only accepts
/// requests whose origin is the API's own or one of <see cref="CorsSettings.AllowedOrigins"/>. The negotiate POST is additionally
/// protected by the regular CSRF check (the SPA passes the XSRF token in the SignalR headers option).
/// </remarks>
/// <param name="next">The next middleware.</param>
/// <param name="cors">The CORS settings.</param>
public sealed class RealtimeOriginMiddleware(RequestDelegate next, IOptions<CorsSettings> cors)
{
    /// <summary>
    /// Processes the request.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <returns>A task that completes when the request is processed.</returns>
    public Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (!IsHubRequest(context.Request.Path) || IsAllowed(context.Request, cors.Value))
        {
            return next(context);
        }

        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    }

    /// <summary>
    /// Determines whether a path belongs to the hub (negotiate included).
    /// </summary>
    /// <param name="path">The request path.</param>
    /// <returns><see langword="true"/> for the hub routes.</returns>
    internal static bool IsHubRequest(PathString path) => path.StartsWithSegments(RealtimeHubSettings.Path, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Determines whether the origin of a request may use the hub. A request without Origin (not a browser) is allowed: it
    /// carries no ambient cookie authority a hostile page could abuse.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <param name="settings">The CORS settings.</param>
    /// <returns><see langword="true"/> when allowed.</returns>
    internal static bool IsAllowed(HttpRequest request, CorsSettings settings)
    {
        string? origin = request.Headers.Origin;
        if (string.IsNullOrEmpty(origin))
        {
            return true;
        }

        var own = $"{request.Scheme}://{request.Host}";
        return string.Equals(origin, own, StringComparison.OrdinalIgnoreCase)
            || settings.AllowedOrigins.Contains(origin, StringComparer.OrdinalIgnoreCase);
    }
}
