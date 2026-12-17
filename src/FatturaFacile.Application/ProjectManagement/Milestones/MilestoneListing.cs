// <copyright file="MilestoneListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Milestones;

/// <summary>The grid columns of the milestones.</summary>
public static class MilestoneListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<PrjMilestone> Columns { get; } = new GridColumnMap<PrjMilestone>()
        .Add("id", x => x.Id)
        .Add("name", x => x.Name)
        .Add("milestone_date", x => x.MilestoneDate)
        .Add("billing_amount", x => x.BillingAmount)
        .Add("is_completed", x => x.IsCompleted)
        .Add("is_billed", x => x.IsBilled);
}
