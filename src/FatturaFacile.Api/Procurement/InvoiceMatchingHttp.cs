// <copyright file="InvoiceMatchingHttp.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Grid;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Application.Procurement.ThreeWayMatching;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The request parsing of the invoice matching and three-way match listings.
/// </summary>
public static class InvoiceMatchingHttp
{
    /// <summary>
    /// Builds the matching run listing query from the query string.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListInvoiceMatchRunsQuery ReadRuns(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListInvoiceMatchRunsQuery(
            GridRequestReader.Read(query),
            Status: Text(query, "status"),
            MatchType: Text(query, "match_type"),
            SupplierId: Text(query, "supplier_id"),
            Search: Text(query, "search"),
            Queue: Text(query, "queue"));
    }

    /// <summary>
    /// Builds the three-way match listing query from the query string.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListThreeWayMatchesQuery ReadThreeWay(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListThreeWayMatchesQuery(GridRequestReader.Read(query), Text(query, "match_status"));
    }

    private static string? Text(IQueryCollection query, string name) =>
        query.TryGetValue(name, out var values) && !string.IsNullOrWhiteSpace(values.ToString()) ? values.ToString() : null;
}
