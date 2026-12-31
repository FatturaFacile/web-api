// <copyright file="ReportDefinitionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>A saved report.</summary>
public sealed record ReportDefinitionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the owner.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the indicators.</summary>
    public IReadOnlyList<string> Kpis { get; init; } = [];

    /// <summary>Gets the period preset.</summary>
    public string PeriodPreset { get; init; } = string.Empty;

    /// <summary>Gets the first day of a custom period.</summary>
    public DateOnly? FromDate { get; init; }

    /// <summary>Gets the last day of a custom period.</summary>
    public DateOnly? ToDate { get; init; }

    /// <summary>Gets the comparison.</summary>
    public string Compare { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the report is shared.</summary>
    public bool IsShared { get; init; }

    /// <summary>Gets a value indicating whether the caller owns the report.</summary>
    public bool IsOwner { get; init; }
}
