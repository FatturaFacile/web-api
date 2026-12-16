// <copyright file="BudgetVersionFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>The fields of a budget version.</summary>
public abstract record BudgetVersionFields
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public Optional<int?> FiscalYear { get; init; }

    /// <summary>Gets the first day of the fiscal year.</summary>
    public Optional<DateOnly?> YearStart { get; init; }

    /// <summary>Gets the kind of version.</summary>
    public Optional<string?> VersionType { get; init; }

    /// <summary>Gets the kind of scenario.</summary>
    public Optional<string?> ScenarioKind { get; init; }

    /// <summary>Gets the granularity.</summary>
    public Optional<string?> Granularity { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the twelve seasonal weights.</summary>
    public Optional<IReadOnlyList<decimal>?> SeasonalWeights { get; init; }
}
