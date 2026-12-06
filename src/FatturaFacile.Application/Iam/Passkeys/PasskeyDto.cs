// <copyright file="PasskeyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// A passkey as listed to its owner.
/// </summary>
public sealed record PasskeyDto
{
    /// <summary>
    /// Gets the identifier.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the user chosen name.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the authenticator model identifier.
    /// </summary>
    public string? Aaguid { get; init; }

    /// <summary>
    /// Gets the creation time.
    /// </summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>
    /// Gets the last use.
    /// </summary>
    public DateTime? LastUsedAt { get; init; }
}
