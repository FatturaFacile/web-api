// <copyright file="QmcScheduleSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Schedules;

/// <summary>What one run of the maintenance schedules did for a tenant.</summary>
public sealed record QmcScheduleSummaryDto
{
    /// <summary>Gets a value indicating whether nothing was written.</summary>
    public bool DryRun { get; init; }

    /// <summary>Gets the due plans.</summary>
    public int PlansDue { get; init; }

    /// <summary>Gets those due by meter only.</summary>
    public int MeterTriggered { get; init; }

    /// <summary>Gets the work orders opened, or to open.</summary>
    public int WorkOrdersCreated { get; init; }

    /// <summary>Gets the plans that already have an open work order.</summary>
    public int SkippedOpenWorkOrder { get; init; }

    /// <summary>Gets the plans that could not open one.</summary>
    public int Failed { get; init; }

    /// <summary>Gets the instruments overdue.</summary>
    public int CalibrationsOverdue { get; init; }

    /// <summary>Gets the work orders opened.</summary>
    public IReadOnlyList<Guid> WorkOrderIds { get; init; } = [];

    /// <summary>Gets the codes of the instruments overdue.</summary>
    public IReadOnlyList<string> OverdueInstruments { get; init; } = [];
}
