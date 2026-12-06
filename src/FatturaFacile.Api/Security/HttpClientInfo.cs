// <copyright file="HttpClientInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Infrastructure.Identity;

namespace FatturaFacile.Api.Security;

/// <summary>
/// <see cref="IClientInfo"/> read from the current HTTP request (the forwarded headers middleware has already restored
/// the address behind a reverse proxy).
/// </summary>
/// <param name="accessor">The HTTP context accessor.</param>
public sealed class HttpClientInfo(IHttpContextAccessor accessor) : IClientInfo
{
    private const int MaxUserAgentLength = 500;

    /// <inheritdoc/>
    public string? IpAddress => accessor.HttpContext?.Connection.RemoteIpAddress?.ToString();

    /// <inheritdoc/>
    public string? UserAgent
    {
        get
        {
            var value = accessor.HttpContext?.Request.Headers.UserAgent.ToString();
            var trimmed = value is { Length: > MaxUserAgentLength } ? value[..MaxUserAgentLength] : value;
            return string.IsNullOrWhiteSpace(trimmed) ? null : trimmed;
        }
    }

    /// <inheritdoc/>
    public bool UsesCookies
    {
        get
        {
            var request = accessor.HttpContext?.Request;
            return request is not null
                && (IsTrue(request.Query["useCookies"]) || IsTrue(request.Query["useSessionCookies"]) || request.Cookies.ContainsKey(AuthSettings.SessionCookieName));
        }
    }

    /// <inheritdoc/>
    public Guid? CurrentSessionId =>
        Guid.TryParse(accessor.HttpContext?.User.FindFirst(FatturaFacileClaimTypes.SessionId)?.Value, CultureInfo.InvariantCulture, out var id) ? id : null;

    private static bool IsTrue(string? value) => bool.TryParse(value, out var flag) && flag;
}
