// <copyright file="PreservationTimestampInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The time stamp authority fields of a request to save the settings: a field that is absent stays as it is, a null clears it.</summary>
public sealed record PreservationTimestampInput
{
    /// <summary>Gets the https address of the authority.</summary>
    public Optional<string?> TsaUrl { get; init; }

    /// <summary>Gets the user name.</summary>
    public Optional<string?> TsaUsername { get; init; }

    /// <summary>Gets the password.</summary>
    public Optional<string?> TsaPassword { get; init; }

    /// <summary>Gets the name of the provider.</summary>
    public Optional<string?> TsaProviderName { get; init; }

    /// <summary>Gets a value indicating whether the provider is declared qualified.</summary>
    public Optional<bool?> TsaDeclaredQualified { get; init; }
}
