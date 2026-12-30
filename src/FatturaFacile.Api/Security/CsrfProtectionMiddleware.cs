// <copyright file="CsrfProtectionMiddleware.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Errors;
using FatturaFacile.Application.Platform.Access;
using Microsoft.AspNetCore.Antiforgery;

namespace FatturaFacile.Api.Security;

/// <summary>
/// Double-submit CSRF protection of the cookie-authenticated SPA (Laravel Sanctum "VerifyCsrfToken" parity): every
/// unsafe request that carries the session cookie, or that asks for a cookie login, must send the request token in the
/// "X-XSRF-TOKEN" header. Bearer-token clients (WPF) send no cookie and are not affected. A failure is a 419 problem.
/// </summary>
/// <param name="next">The next middleware.</param>
/// <param name="antiforgery">The antiforgery service.</param>
public sealed class CsrfProtectionMiddleware(RequestDelegate next, IAntiforgery antiforgery)
{
    /// <summary>
    /// The code of a CSRF failure.
    /// </summary>
    public const string CsrfTokenMismatch = "csrf_token_mismatch";

    /// <summary>
    /// The status of a CSRF failure ("Page Expired", as in Laravel).
    /// </summary>
    public const int Status = 419;

    /// <summary>
    /// Determines whether a request must carry a valid antiforgery token.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <returns><see langword="true"/> for unsafe cookie-authenticated or cookie-login requests.</returns>
    public static bool RequiresValidation(HttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return !RequestMethods.IsSafe(request.Method)
            && (CarriesSession(request.Cookies)
                || IsTrue(request.Query["useCookies"])
                || IsTrue(request.Query["useSessionCookies"]));
    }

    /// <summary>
    /// Validates the antiforgery token when required.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <param name="writer">The problem writer.</param>
    /// <returns>A task that completes when the request is processed.</returns>
    public Task InvokeAsync(HttpContext context, ProblemResponseWriter writer)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(writer);
        return InvokeCoreAsync(context, writer);
    }

    private static bool CarriesSession(IRequestCookieCollection cookies) =>
        cookies.ContainsKey(AuthSettings.SessionCookieName) || cookies.ContainsKey(AuthSettings.ImpersonationCookieName);

    private static bool IsTrue(string? value) => bool.TryParse(value, out var flag) && flag;

    private async Task InvokeCoreAsync(HttpContext context, ProblemResponseWriter writer)
    {
        if (RequiresValidation(context.Request) && !await IsValidAsync(context).ConfigureAwait(false))
        {
            await writer.WriteAsync(context, new ProblemDescriptor(Status, CsrfTokenMismatch, "The CSRF token is invalid or expired.")).ConfigureAwait(false);
            return;
        }

        await next(context).ConfigureAwait(false);
    }

    /// <summary>
    /// Checks the token. It may be a form field, so the check reads the form: an unreadable body carries no valid token.
    /// </summary>
    /// <param name="context">The request.</param>
    /// <returns>True when the request carries a valid token.</returns>
    private async Task<bool> IsValidAsync(HttpContext context)
    {
        try
        {
            return await antiforgery.IsRequestValidAsync(context).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is AntiforgeryValidationException or InvalidDataException or IOException)
        {
            return false;
        }
    }
}
