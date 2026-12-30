// <copyright file="SiemSessionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>An open or ended session.</summary>
public sealed record SiemSessionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the account.</summary>
    public SiemUserDto? User { get; init; }

    /// <summary>Gets the account identifier.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the client kind.</summary>
    public string ClientPlatform { get; init; } = string.Empty;

    /// <summary>Gets the address.</summary>
    public string? IpAddress { get; init; }

    /// <summary>Gets the country.</summary>
    public string? GeoCountryCode { get; init; }

    /// <summary>Gets the city.</summary>
    public string? GeoCity { get; init; }

    /// <summary>Gets the user agent.</summary>
    public string? UserAgent { get; init; }

    /// <summary>Gets the device.</summary>
    public string? DeviceFingerprint { get; init; }

    /// <summary>Gets the start.</summary>
    public DateTime StartedAt { get; init; }

    /// <summary>Gets the last activity.</summary>
    public DateTime LastActivityAt { get; init; }

    /// <summary>Gets the absolute expiry of the policy.</summary>
    public DateTime? ExpiresAt { get; init; }

    /// <summary>Gets the revocation.</summary>
    public DateTime? RevokedAt { get; init; }

    /// <summary>Gets who revoked.</summary>
    public Guid? RevokedByUserId { get; init; }

    /// <summary>Gets why it was revoked.</summary>
    public string? RevocationReason { get; init; }

    /// <summary>Gets or initializes a value indicating whether it is the session of this request.</summary>
    public bool IsCurrent { get; init; }

    /// <summary>Gets "active", "revoked" or "expired".</summary>
    public string Status { get; init; } = string.Empty;
}
