// <copyright file="SecurityHeadersMiddleware.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Middleware;

/// <summary>
/// Adds the OWASP-recommended response headers of a JSON API (no framing, no sniffing, no referrer, locked-down CSP).
/// </summary>
/// <param name="next">The next middleware.</param>
public sealed class SecurityHeadersMiddleware(RequestDelegate next)
{
    /// <summary>
    /// The request item an endpoint sets to replace the content security policy of its own response.
    /// </summary>
    public const string ContentSecurityPolicyItem = "FatturaFacile.ContentSecurityPolicy";

    private const string ContentSecurityPolicyHeader = "Content-Security-Policy";

    /// <summary>
    /// Gets the headers added to every response.
    /// </summary>
    public static IReadOnlyDictionary<string, string> Headers { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["X-Content-Type-Options"] = "nosniff",
        ["X-Frame-Options"] = "DENY",
        ["Referrer-Policy"] = "no-referrer",
        ["Content-Security-Policy"] = "default-src 'none'; frame-ancestors 'none'",
        ["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()",
        ["Cross-Origin-Opener-Policy"] = "same-origin",
    };

    /// <summary>
    /// Processes the request.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <returns>A task that completes when the request is processed.</returns>
    public Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.Response.OnStarting(() =>
        {
            foreach (var (name, value) in Headers)
            {
                context.Response.Headers[name] = value;
            }

            if (context.Items.TryGetValue(ContentSecurityPolicyItem, out var policy) && policy is string replacement)
            {
                context.Response.Headers[ContentSecurityPolicyHeader] = replacement;
            }

            return Task.CompletedTask;
        });
        return next(context);
    }
}
