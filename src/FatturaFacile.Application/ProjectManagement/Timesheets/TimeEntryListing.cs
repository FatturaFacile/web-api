// <copyright file="TimeEntryListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The grid columns of time entries and rate cards.</summary>
public static class TimeEntryListing
{
    /// <summary>Gets the columns of time entries.</summary>
    public static GridColumnMap<PrjTimeEntry> Entries { get; } = new GridColumnMap<PrjTimeEntry>()
        .Add("id", x => x.Id)
        .Add("work_date", x => x.WorkDate)
        .Add("hours_worked", x => x.HoursWorked)
        .Add("total_cost", x => x.TotalCost)
        .Add("status", x => x.Status);

    /// <summary>Gets the columns of rate cards.</summary>
    public static GridColumnMap<PrjRateCard> RateCards { get; } = new GridColumnMap<PrjRateCard>()
        .Add("id", x => x.Id)
        .Add("role", x => x.Role)
        .Add("cost_rate", x => x.CostRate)
        .Add("bill_rate", x => x.BillRate)
        .Add("valid_from", x => x.ValidFrom);
}
