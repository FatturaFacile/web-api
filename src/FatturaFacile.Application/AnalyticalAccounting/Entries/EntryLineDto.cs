// <copyright file="EntryLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>A line of an analytical entry (Laravel "EntryResource" "lines").</summary>
public sealed record EntryLineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the position in the entry, from 1.</summary>
    public int LineNumber { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the profit center.</summary>
    public Guid? ProfitCenterId { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the product line.</summary>
    public Guid? ProductLineId { get; init; }

    /// <summary>Gets the cost element type.</summary>
    public string CostElementType { get; init; } = string.Empty;

    /// <summary>Gets the signed amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the share of the posting line, when the line comes from an allocation vector.</summary>
    public decimal? SplitPercentage { get; init; }

    /// <summary>Gets how the dimensions were found: MANUAL, RULE or MASTER_DEFAULT.</summary>
    public string DerivationSource { get; init; } = string.Empty;

    /// <summary>Gets the provenance of every dimension and the rules used.</summary>
    public JsonElement? DerivationMeta { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }
}
