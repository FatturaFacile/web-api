// <copyright file="DmsPreservationLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>A link of the preservation chain.</summary>
public sealed record DmsPreservationLinkDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the position in the chain.</summary>
    public int Sequence { get; init; }

    /// <summary>Gets the anchored package.</summary>
    public Guid PackageId { get; init; }

    /// <summary>Gets the hash of the package when it was anchored.</summary>
    public string PackageHash { get; init; } = string.Empty;

    /// <summary>Gets the hash of the link before this one.</summary>
    public string PreviousLinkHash { get; init; } = string.Empty;

    /// <summary>Gets the hash of this link.</summary>
    public string LinkHash { get; init; } = string.Empty;

    /// <summary>Gets who anchored the package.</summary>
    public Guid? AnchoredBy { get; init; }

    /// <summary>Gets when the package was anchored.</summary>
    public DateTime? CreatedAt { get; init; }
}
