// <copyright file="CmmsWorkOrderFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>The filters of the work order list.</summary>
public sealed record CmmsWorkOrderFilters
{
    /// <summary>Gets the type.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the priority.</summary>
    public string? Priority { get; init; }

    /// <summary>Gets the asset.</summary>
    public Guid? AssetId { get; init; }

    /// <summary>Gets the plan.</summary>
    public Guid? PlanId { get; init; }

    /// <summary>Gets the assigned user.</summary>
    public Guid? AssignedToUserId { get; init; }

    /// <summary>Gets the first creation day.</summary>
    public DateOnly? From { get; init; }

    /// <summary>Gets the last creation day.</summary>
    public DateOnly? To { get; init; }

    /// <summary>Gets a value indicating whether only open orders past due are listed.</summary>
    public bool Overdue { get; init; }

    /// <summary>Gets the text searched in number and title.</summary>
    public string? Search { get; init; }
}
