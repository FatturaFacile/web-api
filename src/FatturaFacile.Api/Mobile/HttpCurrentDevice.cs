// <copyright file="HttpCurrentDevice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Infrastructure.Identity;

namespace FatturaFacile.Api.Mobile;

/// <summary>
/// <see cref="ICurrentDevice"/> read from the current HTTP request: the session claim of the access token and the "X-Device-Id"
/// header.
/// </summary>
/// <param name="accessor">The HTTP context accessor.</param>
public sealed class HttpCurrentDevice(IHttpContextAccessor accessor) : ICurrentDevice
{
    /// <summary>The header in which the app names its device.</summary>
    public const string DeviceHeader = "X-Device-Id";

    /// <inheritdoc/>
    public Guid? UserSessionId =>
        Guid.TryParse(accessor.HttpContext?.User.FindFirst(FatturaFacileClaimTypes.SessionId)?.Value, CultureInfo.InvariantCulture, out var id) ? id : null;

    /// <inheritdoc/>
    public string? DeviceId
    {
        get
        {
            var value = accessor.HttpContext?.Request.Headers[DeviceHeader].ToString();
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }
    }

    /// <inheritdoc/>
    public string? IpAddress => accessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
}
