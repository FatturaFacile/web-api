// <copyright file="PackageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The reporting package of an entity.</summary>
public sealed record PackageDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the entity.</summary>
    public Guid NodeId { get; init; }

    /// <summary>Gets the origin.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the import instant.</summary>
    public DateTime ImportedAt { get; init; }

    /// <summary>Gets the number of rows.</summary>
    public int LinesCount { get; init; }

    /// <summary>Gets the total debit.</summary>
    public string TotalDebit { get; init; } = string.Empty;

    /// <summary>Gets the total credit.</summary>
    public string TotalCredit { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether it balances.</summary>
    public bool IsBalanced { get; init; }

    /// <summary>Gets the rows.</summary>
    public IReadOnlyList<PackageLineDto> Lines { get; init; } = [];
}
