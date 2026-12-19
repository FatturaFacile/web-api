// <copyright file="DmsPreservationStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The state of the preservation chain.</summary>
public sealed record DmsPreservationStatusDto
{
    /// <summary>Gets how many links the chain has.</summary>
    public int Links { get; init; }

    /// <summary>Gets the position of the last link; zero for an empty chain.</summary>
    public int HeadSequence { get; init; }

    /// <summary>Gets the hash of the last link; the genesis hash for an empty chain.</summary>
    public string HeadHash { get; init; } = string.Empty;

    /// <summary>Gets when the last link was made.</summary>
    public DateTime? LastAnchoredAt { get; init; }

    /// <summary>Gets how many closed packages wait to be anchored.</summary>
    public int PendingPackages { get; init; }

    /// <summary>Gets a value indicating whether every link still checks out.</summary>
    public bool IsIntact { get; init; }
}
