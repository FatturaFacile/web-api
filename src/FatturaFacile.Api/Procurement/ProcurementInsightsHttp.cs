// <copyright file="ProcurementInsightsHttp.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Srm;
using FatturaFacile.Application.Procurement.Suggestions;
using FatturaFacile.Application.Procurement.Suppliers;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// Reads the query strings of the procurement insight endpoints: evaluations, offers, purchase suggestions, expiring documents and
/// SRM scorecards.
/// </summary>
public static class ProcurementInsightsHttp
{
    /// <summary>
    /// Builds the evaluation listing query from the query string.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListSupplierEvaluationsQuery ReadEvaluations(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListSupplierEvaluationsQuery(GridRequestReader.Read(query), QueryGuids.Read(Text(query, "supplier_id")));
    }

    /// <summary>
    /// Builds the offers query from the query string.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListSupplierOffersQuery ReadOffers(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListSupplierOffersQuery(Text(query, "sku"), Text(query, "quantity"));
    }

    /// <summary>
    /// Builds the purchase suggestion listing query from the query string.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListPurchaseSuggestionsQuery ReadSuggestions(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListPurchaseSuggestionsQuery(GridRequestReader.Read(query), Text(query, "status"));
    }

    /// <summary>
    /// Builds the expiring documents query from the query string.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListExpiringSupplierDocumentsQuery ReadExpiringDocuments(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListExpiringSupplierDocumentsQuery(Text(query, "days"));
    }

    /// <summary>
    /// Builds the SRM scorecard listing query from the query string; only "from" and "to" are read as the period.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListSrmScorecardsQuery ReadScorecards(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var period = new ProcurementPeriodInput
        {
            From = new Application.Messaging.Optional<string?>(Text(query, "from")),
            To = new Application.Messaging.Optional<string?>(Text(query, "to")),
        };
        return new ListSrmScorecardsQuery(period, Text(query, "search"), Text(query, "tier"), Text(query, "sort"), Text(query, "direction"), Text(query, "page"), Text(query, "per_page"));
    }

    private static string? Text(IQueryCollection query, string name) =>
        query.TryGetValue(name, out var values) && !string.IsNullOrWhiteSpace(values.ToString()) ? values.ToString() : null;
}
