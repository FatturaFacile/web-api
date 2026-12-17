// <copyright file="ConditionReadingFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>The filters of the reading list.</summary>
public sealed record ConditionReadingFilters
{
    /// <summary>Gets the asset.</summary>
    public Guid? AssetId { get; init; }

    /// <summary>Gets the rule.</summary>
    public Guid? RuleId { get; init; }

    /// <summary>Gets the evaluation.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the origin.</summary>
    public string? Source { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly? From { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly? To { get; init; }
}
