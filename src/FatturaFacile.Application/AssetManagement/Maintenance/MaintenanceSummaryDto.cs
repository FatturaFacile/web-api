// <copyright file="MaintenanceSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>The maintenance totals of an asset (Laravel "MaintenanceManagementService::maintenanceSummary").</summary>
public sealed record MaintenanceSummaryDto
{
    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the number of work orders.</summary>
    public int WorkOrdersTotal { get; init; }

    /// <summary>Gets the number of open work orders.</summary>
    public int WorkOrdersOpen { get; init; }

    /// <summary>Gets the number of completed work orders.</summary>
    public int WorkOrdersCompleted { get; init; }

    /// <summary>Gets the labor cost of the completed work orders, with two decimals.</summary>
    public string LaborCost { get; init; } = "0.00";

    /// <summary>Gets the parts cost of the completed work orders, with two decimals.</summary>
    public string PartsCost { get; init; } = "0.00";

    /// <summary>Gets the external service cost of the completed work orders, with two decimals.</summary>
    public string ExternalServiceCost { get; init; } = "0.00";

    /// <summary>Gets the total cost of the completed work orders, with two decimals.</summary>
    public string TotalCost { get; init; } = "0.00";

    /// <summary>Gets the cost of the completed work orders capitalized as an upgrade, with two decimals.</summary>
    public string CapitalizedCost { get; init; } = "0.00";

    /// <summary>Gets the downtime hours of the completed work orders, with two decimals.</summary>
    public string DowntimeHours { get; init; } = "0.00";

    /// <summary>Gets when the last work order was completed.</summary>
    public DateTime? LastCompletedAt { get; init; }

    /// <summary>Gets the mean days between corrective failures.</summary>
    public decimal? MeanDaysBetweenFailures { get; init; }

    /// <summary>Gets the mean hours to repair a corrective failure.</summary>
    public decimal? MeanTimeToRepairHours { get; init; }
}
