// <copyright file="SbcCpqConfigurationListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.CpqConfigurations;

/// <summary>
/// Listing rules of the technical CPQ configuration records: the grid columns and the order.
/// </summary>
public sealed class SbcCpqConfigurationListing : ISbcListing<SbcCpqConfiguration>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SbcCpqConfiguration> Columns { get; } = new GridColumnMap<SbcCpqConfiguration>()
        .Add("id", e => e.Id)
        .Add("dossier_id", e => e.DossierId)
        .Add("quote_id", e => e.QuoteId)
        .Add("configuration_code", e => e.ConfigurationCode)
        .Add("product_family", e => e.ProductFamily)
        .Add("has_constraint_conflict", e => e.HasConstraintConflict)
        .Add("total_bom_cost", e => e.TotalBomCost)
        .Add("configured_list_price", e => e.ConfiguredListPrice)
        .Add("net_configured_price", e => e.NetConfiguredPrice)
        .Add("calculated_margin_pct", e => e.CalculatedMarginPct)
        .Add("currency", e => e.Currency)
        .Add("status", e => e.Status)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public static IOrderedQueryable<SbcCpqConfiguration> Order(IQueryable<SbcCpqConfiguration> query) =>
        query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
}
