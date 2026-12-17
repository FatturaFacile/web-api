// <copyright file="QmcWorkOrderFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>The filters of the work orders.</summary>
public sealed record QmcWorkOrderFilters
{
    /// <summary>Gets the priority.</summary>
    public string? Priority { get; init; }

    /// <summary>Gets the asset.</summary>
    public Guid? AssetId { get; init; }

    /// <summary>Gets the kind of work.</summary>
    public string? Kind { get; init; }

    /// <summary>Gets the effective status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the technician.</summary>
    public Guid? AssigneeId { get; init; }

    /// <summary>Gets the first scheduled date.</summary>
    public DateOnly? From { get; init; }

    /// <summary>Gets the last scheduled date.</summary>
    public DateOnly? To { get; init; }

    /// <summary>Gets a value indicating whether only late work orders are listed.</summary>
    public bool Overdue { get; init; }

    /// <summary>Gets the text searched.</summary>
    public string? Search { get; init; }
}
