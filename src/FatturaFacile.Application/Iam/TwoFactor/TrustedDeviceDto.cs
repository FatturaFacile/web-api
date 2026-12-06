// <copyright file="TrustedDeviceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// A trusted device of the signed-in user.
/// </summary>
public sealed record TrustedDeviceDto
{
    /// <summary>
    /// Gets the identifier.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the label chosen by the user.
    /// </summary>
    public string? Label { get; init; }

    /// <summary>
    /// Gets the address the device was trusted from.
    /// </summary>
    public string? IpAddress { get; init; }

    /// <summary>
    /// Gets the instant the device was last used.
    /// </summary>
    public DateTime? LastUsedAt { get; init; }

    /// <summary>
    /// Gets the instant the device was trusted.
    /// </summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>
    /// Gets the instant the trust expires.
    /// </summary>
    public DateTime ExpiresAt { get; init; }
}
