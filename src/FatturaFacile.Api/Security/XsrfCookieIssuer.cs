// <copyright file="XsrfCookieIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Antiforgery;

namespace FatturaFacile.Api.Security;

/// <summary>
/// Issues the antiforgery token pair: the HttpOnly cookie token and the JavaScript-readable "XSRF-TOKEN" cookie that
/// the SPA echoes in the "X-XSRF-TOKEN" header. The request token is bound to the current user, so the SPA fetches a
/// fresh one after login and logout.
/// </summary>
/// <param name="antiforgery">The antiforgery service.</param>
public sealed class XsrfCookieIssuer(IAntiforgery antiforgery)
{
    /// <summary>
    /// Removes the readable token cookie.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    [SuppressMessage("Major Vulnerability", "S3330:Creating cookies without the \"HttpOnly\" flag is security-sensitive", Justification = "The double-submit token cookie must be readable by the SPA; the HttpOnly cookie token protects it.")]
    public static void Clear(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.Response.Cookies.Delete(AuthSettings.XsrfCookieName, new CookieOptions { Secure = true, SameSite = SameSiteMode.Lax, Path = "/" });
    }

    /// <summary>
    /// Generates and stores a token pair on the response.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    [SuppressMessage("Major Vulnerability", "S3330:Creating cookies without the \"HttpOnly\" flag is security-sensitive", Justification = "The double-submit token cookie must be readable by the SPA; the HttpOnly cookie token protects it.")]
    [SuppressMessage("Security", "SCS0009:The cookie is missing HttpOnly flag", Justification = "The double-submit token cookie must be readable by the SPA; the HttpOnly cookie token protects it.")]
    public void Issue(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var tokens = antiforgery.GetAndStoreTokens(context);
        context.Response.Cookies.Append(AuthSettings.XsrfCookieName, tokens.RequestToken ?? string.Empty, new CookieOptions
        {
            HttpOnly = false,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            IsEssential = true,
        });
    }
}
