// <copyright file="MrpRunListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.MrpPlanning;

namespace FatturaFacile.Application.MrpPlanning.Runs;

/// <summary>The grid columns of the runs.</summary>
public static class MrpRunListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<MrpRunExecution> Columns { get; } = new GridColumnMap<MrpRunExecution>()
        .Add("id", x => x.Id)
        .Add("run_code", x => x.RunCode)
        .Add("status", x => x.Status)
        .Add("run_mode", x => x.RunMode)
        .Add("planning_horizon_days", x => x.PlanningHorizonDays)
        .Add("started_at", x => x.StartedAt);
}
