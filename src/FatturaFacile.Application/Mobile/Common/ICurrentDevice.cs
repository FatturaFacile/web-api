// <copyright file="ICurrentDevice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// What the request says about the device of the mobile app that sends it: the session of the access token and the
/// "X-Device-Id" header (Laravel "ResolvesMobileContext").
/// </summary>
public interface ICurrentDevice
{
    /// <summary>Gets the server-side session of the access token of the request, when it carries one.</summary>
    public Guid? UserSessionId { get; }

    /// <summary>Gets the device identifier sent in the "X-Device-Id" header, when present.</summary>
    public string? DeviceId { get; }

    /// <summary>Gets the address of the caller, when known.</summary>
    public string? IpAddress { get; }
}
