// <copyright file="InspectionFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>The filters of the inspection list.</summary>
public sealed record InspectionFilters
{
    /// <summary>Gets the status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the type.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the plan.</summary>
    public Guid? PlanId { get; init; }

    /// <summary>Gets the kind of referenced record.</summary>
    public string? ReferenceType { get; init; }

    /// <summary>Gets the lot number.</summary>
    public string? LotNumber { get; init; }

    /// <summary>Gets the inspector.</summary>
    public Guid? InspectorId { get; init; }

    /// <summary>Gets the first day of creation.</summary>
    public DateOnly? From { get; init; }

    /// <summary>Gets the last day of creation.</summary>
    public DateOnly? To { get; init; }

    /// <summary>Gets a part of the number, lot or serial number.</summary>
    public string? Search { get; init; }
}
