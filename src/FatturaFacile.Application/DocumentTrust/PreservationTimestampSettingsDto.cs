// <copyright file="PreservationTimestampSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The time stamp authority of a company; the credentials never leave the server.</summary>
public sealed record PreservationTimestampSettingsDto
{
    /// <summary>Gets the https address of the authority.</summary>
    public string? TsaUrl { get; init; }

    /// <summary>Gets the name of the provider.</summary>
    public string? TsaProviderName { get; init; }

    /// <summary>Gets a value indicating whether the company declares the provider qualified.</summary>
    public bool TsaDeclaredQualified { get; init; }

    /// <summary>Gets a value indicating whether a user name is stored.</summary>
    public bool HasUsername { get; init; }

    /// <summary>Gets a value indicating whether a password is stored.</summary>
    public bool HasPassword { get; init; }

    /// <summary>Gets a value indicating whether packages are time stamped when they are closed.</summary>
    public bool Enabled { get; init; }
}
