// <copyright file="NcrFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>The filters of the non-conformity list.</summary>
public sealed record NcrFilters
{
    /// <summary>Gets the status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the severity.</summary>
    public string? Severity { get; init; }

    /// <summary>Gets the source.</summary>
    public string? Source { get; init; }

    /// <summary>Gets the owner.</summary>
    public Guid? OwnerId { get; init; }

    /// <summary>Gets the first detection date.</summary>
    public DateOnly? From { get; init; }

    /// <summary>Gets the last detection date.</summary>
    public DateOnly? To { get; init; }

    /// <summary>Gets a part of the number or title.</summary>
    public string? Search { get; init; }

    /// <summary>Gets the extended status.</summary>
    public string? ExtendedStatus { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the lot.</summary>
    public string? LotNumber { get; init; }

    /// <summary>Gets a value indicating whether only the overdue ones are wanted.</summary>
    public bool Overdue { get; init; }
}
