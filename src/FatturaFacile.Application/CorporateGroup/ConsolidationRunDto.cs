// <copyright file="ConsolidationRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>A stored consolidation run.</summary>
public sealed record ConsolidationRunDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the first day.</summary>
    public DateOnly PeriodStart { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly PeriodEnd { get; init; }

    /// <summary>Gets the currency.</summary>
    public string GroupCurrency { get; init; } = string.Empty;

    /// <summary>Gets the companies.</summary>
    public IReadOnlyList<Guid> CompanyIds { get; init; } = [];

    /// <summary>Gets the rates.</summary>
    public IReadOnlyDictionary<string, decimal> ExchangeRates { get; init; } = new Dictionary<string, decimal>(StringComparer.Ordinal);

    /// <summary>Gets the statements.</summary>
    public ConsolidationSummaryDto Summary { get; init; } = new();

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the user who ran the consolidation.</summary>
    public Guid? CreatedBy { get; init; }
}
