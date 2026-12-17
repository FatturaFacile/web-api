// <copyright file="PflListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>The sortable and filterable columns of the portfolio lists.</summary>
public static class PflListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<PflProject> Columns { get; } = new GridColumnMap<PflProject>()
        .Add("id", x => x.Id)
        .Add("project_code", x => x.ProjectCode)
        .Add("name", x => x.Name)
        .Add("status", x => x.Status)
        .Add("project_type", x => x.ProjectType)
        .Add("billing_model", x => x.BillingModel)
        .Add("start_date", x => x.StartDate)
        .Add("target_end_date", x => x.TargetEndDate)
        .Add("planned_revenue", x => x.PlannedRevenue)
        .Add("percent_complete", x => x.PercentComplete)
        .Add("created_at", x => x.CreatedAt);
}
