// <copyright file="AccessLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>A record of the access audit log.</summary>
public sealed record AccessLogDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the position in the chain.</summary>
    public long ChainSequence { get; init; }

    /// <summary>Gets the event.</summary>
    public string EventType { get; init; } = string.Empty;

    /// <summary>Gets the anomaly.</summary>
    public string? Anomaly { get; init; }

    /// <summary>Gets the account.</summary>
    public SiemUserDto? User { get; init; }

    /// <summary>Gets the account identifier.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the masked e-mail.</summary>
    public string? EmailAttempted { get; init; }

    /// <summary>Gets the address.</summary>
    public string? IpAddress { get; init; }

    /// <summary>Gets the country.</summary>
    public string? GeoCountryCode { get; init; }

    /// <summary>Gets the city.</summary>
    public string? GeoCity { get; init; }

    /// <summary>Gets the latitude.</summary>
    public double? GeoLatitude { get; init; }

    /// <summary>Gets the longitude.</summary>
    public double? GeoLongitude { get; init; }

    /// <summary>Gets the user agent.</summary>
    public string? UserAgent { get; init; }

    /// <summary>Gets the client kind.</summary>
    public string ClientPlatform { get; init; } = string.Empty;

    /// <summary>Gets the device.</summary>
    public string? DeviceFingerprint { get; init; }

    /// <summary>Gets or initializes a value indicating whether an administrator acted.</summary>
    public bool IsSysadminAction { get; init; }

    /// <summary>Gets the details.</summary>
    public System.Text.Json.JsonElement Metadata { get; init; }

    /// <summary>Gets the instant.</summary>
    public DateTime OccurredAt { get; init; }

    /// <summary>Gets the previous hash.</summary>
    public string PreviousHash { get; init; } = string.Empty;

    /// <summary>Gets the hash.</summary>
    public string ImmutableHash { get; init; } = string.Empty;

    /// <summary>Gets or initializes a value indicating whether the content matches the hash.</summary>
    public bool HashVerified { get; init; }
}
