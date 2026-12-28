// <copyright file="AuthSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Security;

/// <summary>
/// Authentication settings (section "Auth").
/// </summary>
public sealed class AuthSettings
{
    /// <summary>
    /// The configuration section name.
    /// </summary>
    public const string SectionName = "Auth";

    /// <summary>
    /// The name of the HttpOnly session cookie of the SPA ("__Host-" prefix: Secure, host-only, path "/").
    /// </summary>
    public const string SessionCookieName = "__Host-fatturafacile_session";

    /// <summary>
    /// The name of the HttpOnly cookie that carries a support impersonation next to the session of the owner.
    /// </summary>
    public const string ImpersonationCookieName = "__Host-fatturafacile_impersonation";

    /// <summary>
    /// The name of the HttpOnly antiforgery cookie token.
    /// </summary>
    public const string AntiforgeryCookieName = "__Host-fatturafacile_csrf";

    /// <summary>
    /// The name of the JavaScript-readable cookie holding the request token (read by Angular's HttpClient).
    /// </summary>
    public const string XsrfCookieName = "XSRF-TOKEN";

    /// <summary>
    /// The request header carrying the antiforgery request token.
    /// </summary>
    public const string XsrfHeaderName = "X-XSRF-TOKEN";

    /// <summary>
    /// Gets or sets the session lifetime of the SPA cookie, in minutes (sliding).
    /// </summary>
    public int SessionLifetimeMinutes { get; set; } = 120;

    /// <summary>
    /// Gets or sets the lifetime of a bearer access token, in minutes.
    /// </summary>
    public int AccessTokenLifetimeMinutes { get; set; } = 60;

    /// <summary>
    /// Gets or sets the lifetime of a bearer refresh token, in days.
    /// </summary>
    public int RefreshTokenLifetimeDays { get; set; } = 14;

    /// <summary>
    /// Gets or sets a value indicating whether the public self-registration endpoint is enabled.
    /// </summary>
    public bool AllowRegistration { get; set; }
}
