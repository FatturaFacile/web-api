// <copyright file="GoalListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>The columns of the lists of the goals a grid can sort and filter by.</summary>
public static class GoalListing
{
    /// <summary>Gets the columns of the goal cycles.</summary>
    public static GridColumnMap<GoalCycle> Cycles { get; } = new GridColumnMap<GoalCycle>()
        .Add("id", x => x.Id)
        .Add("name", x => x.Name)
        .Add("starts_on", x => x.StartsOn)
        .Add("ends_on", x => x.EndsOn)
        .Add("status", x => x.Status);

    /// <summary>Gets the columns of the goals.</summary>
    public static GridColumnMap<Goal> Goals { get; } = new GridColumnMap<Goal>()
        .Add("id", x => x.Id)
        .Add("goal_cycle_id", x => x.GoalCycleId)
        .Add("level", x => x.Level)
        .Add("title", x => x.Title)
        .Add("status", x => x.Status)
        .Add("progress", x => x.Progress)
        .Add("weight", x => x.Weight)
        .Add("due_on", x => x.DueOn);

    /// <summary>Gets the columns of the check-ins.</summary>
    public static GridColumnMap<GoalCheckIn> CheckIns { get; } = new GridColumnMap<GoalCheckIn>()
        .Add("id", x => x.Id)
        .Add("progress", x => x.Progress)
        .Add("checked_in_at", x => x.CheckedInAt);
}
