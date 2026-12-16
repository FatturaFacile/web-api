// <copyright file="JobListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>The columns of the list of jobs the grid can sort, filter and group by.</summary>
public static class JobListing
{
    /// <summary>Gets the columns of the list.</summary>
    public static GridColumnMap<ControllingJob> Columns { get; } = new GridColumnMap<ControllingJob>()
        .Add("id", j => j.Id)
        .Add("code", j => j.Code)
        .Add("name", j => j.Name)
        .Add("status", j => j.Status)
        .Add("customer_id", j => j.CustomerId)
        .Add("cost_center_id", j => j.CostCenterId)
        .Add("start_date", j => j.StartDate)
        .Add("end_date", j => j.EndDate)
        .Add("contract_value", j => j.ContractValue)
        .Add("estimated_cost_budget", j => j.EstimatedCostBudget);
}
