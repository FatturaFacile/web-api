// <copyright file="PreservationHoldDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>A legal hold on a package.</summary>
public sealed record PreservationHoldDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the package.</summary>
    public Guid PackageId { get; init; }

    /// <summary>Gets why the package is held.</summary>
    public string Reason { get; init; } = string.Empty;

    /// <summary>Gets who placed the hold.</summary>
    public Guid? PlacedBy { get; init; }

    /// <summary>Gets when the hold was placed.</summary>
    public DateTime PlacedAt { get; init; }

    /// <summary>Gets who released the hold.</summary>
    public Guid? ReleasedBy { get; init; }

    /// <summary>Gets when the hold was released.</summary>
    public DateTime? ReleasedAt { get; init; }
}
