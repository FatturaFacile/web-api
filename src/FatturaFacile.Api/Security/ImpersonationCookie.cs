// <copyright file="ImpersonationCookie.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Authentication.BearerToken;

namespace FatturaFacile.Api.Security;

/// <summary>
/// The impersonation of the SPA: its token travels only in an HttpOnly cookie, next to the session cookie of the owner.
/// While the cookie is present the requests act as the member; when it is removed the owner is back.
/// </summary>
public static class ImpersonationCookie
{
    /// <summary>
    /// Hands the token of the cookie to the bearer scheme, unless the client sends its own credentials.
    /// </summary>
    /// <param name="context">The context of the bearer scheme.</param>
    /// <returns>A completed task.</returns>
    public static Task ReadAsync(MessageReceivedContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (context.Request.Headers.Authorization.Count == 0
            && context.Request.Cookies.TryGetValue(AuthSettings.ImpersonationCookieName, out var token)
            && !string.IsNullOrEmpty(token))
        {
            context.Token = token;
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Stores the token until the impersonation ends.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <param name="token">The token.</param>
    /// <param name="expiresAt">When the impersonation ends (UTC).</param>
    public static void Issue(HttpContext context, string token, DateTime expiresAt)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        var options = Options();
        options.Expires = new DateTimeOffset(DateTime.SpecifyKind(expiresAt, DateTimeKind.Utc));
        context.Response.Cookies.Append(AuthSettings.ImpersonationCookieName, token, options);
    }

    /// <summary>
    /// Removes the cookie when the request carries it.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    public static void Clear(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (context.Request.Cookies.ContainsKey(AuthSettings.ImpersonationCookieName))
        {
            context.Response.Cookies.Delete(AuthSettings.ImpersonationCookieName, Options());
        }
    }

    private static CookieOptions Options() => new()
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Path = "/",
        IsEssential = true,
    };
}
