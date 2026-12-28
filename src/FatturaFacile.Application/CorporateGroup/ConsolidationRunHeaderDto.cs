// <copyright file="ConsolidationRunHeaderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>The run a report is about.</summary>
public sealed record ConsolidationRunHeaderDto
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
}
