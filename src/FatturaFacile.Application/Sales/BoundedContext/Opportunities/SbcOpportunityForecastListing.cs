// <copyright file="SbcOpportunityForecastListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.Opportunities;

/// <summary>
/// Listing rules of the opportunity forecast records: the grid columns and the order.
/// </summary>
public sealed class SbcOpportunityForecastListing : ISbcListing<SbcOpportunityForecast>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SbcOpportunityForecast> Columns { get; } = new GridColumnMap<SbcOpportunityForecast>()
        .Add("id", e => e.Id)
        .Add("dossier_id", e => e.DossierId)
        .Add("lead_id", e => e.LeadId)
        .Add("opportunity_code", e => e.OpportunityCode)
        .Add("title", e => e.Title)
        .Add("kanban_stage", e => e.KanbanStage)
        .Add("win_probability_pct", e => e.WinProbabilityPct)
        .Add("gross_amount", e => e.GrossAmount)
        .Add("weighted_amount", e => e.WeightedAmount)
        .Add("currency", e => e.Currency)
        .Add("forecast_category", e => e.ForecastCategory)
        .Add("sales_quota_target", e => e.SalesQuotaTarget)
        .Add("quota_attainment_pct", e => e.QuotaAttainmentPct)
        .Add("owner_name", e => e.OwnerName)
        .Add("expected_close_date", e => e.ExpectedCloseDate)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public static IOrderedQueryable<SbcOpportunityForecast> Order(IQueryable<SbcOpportunityForecast> query) =>
        query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
}
