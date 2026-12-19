// <copyright file="SignatureTrustSourceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The state of one trusted list.</summary>
public sealed class SignatureTrustSourceDto
{
    /// <summary>Gets the list: eu or ch.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets when the list was last synchronised; <see langword="null"/> if it never was.</summary>
    public DateTime? LastSyncedAt { get; init; }

    /// <summary>Gets the outcome of the last synchronisation: ok, failed or <see langword="null"/>.</summary>
    public string? LastStatus { get; init; }

    /// <summary>Gets the message of the last synchronisation.</summary>
    public string? LastMessage { get; init; }

    /// <summary>Gets the number of trust anchors the list holds.</summary>
    public int AnchorCount { get; init; }
}
