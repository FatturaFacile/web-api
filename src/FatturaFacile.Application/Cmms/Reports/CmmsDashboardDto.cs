// <copyright file="CmmsDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Cmms;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>The maintenance KPI dashboard.</summary>
public sealed record CmmsDashboardDto : CmmsReliabilityDto
{
    /// <summary>Initializes a new instance of the <see cref="CmmsDashboardDto"/> class.</summary>
    /// <param name="metrics">The figures.</param>
    public CmmsDashboardDto(CmmsReliabilityMetrics metrics)
        : base(metrics)
    {
    }

    /// <summary>Gets the open work orders.</summary>
    public int OpenWorkOrders { get; init; }

    /// <summary>Gets the overdue work orders.</summary>
    public int OverdueWorkOrders { get; init; }

    /// <summary>Gets the share of the orders of the period that are not corrective.</summary>
    public decimal PreventiveRatio { get; init; }

    /// <summary>Gets the costs of the orders of the period.</summary>
    public CmmsCostDto MaintenanceCost { get; init; } = new(0m, 0m, 0m);

    /// <summary>Gets the completed or closed orders of the period.</summary>
    public int CompletedWorkOrders { get; init; }

    /// <summary>Gets the orders of the period by status.</summary>
    public IReadOnlyDictionary<string, int> WorkOrdersByStatus { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>Gets the orders of the period by type.</summary>
    public IReadOnlyDictionary<string, int> WorkOrdersByType { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);
}
