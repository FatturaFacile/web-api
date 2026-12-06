// <copyright file="DropshipmentHttp.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Grid;
using FatturaFacile.Application.Procurement.Dropshipments;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The request parsing of the dropshipment controller.
/// </summary>
public static class DropshipmentHttp
{
    /// <summary>
    /// Builds the dropshipment listing query from the query string.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListDropshipmentsQuery ReadList(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListDropshipmentsQuery(GridRequestReader.Read(query), Text(query, "status"), Text(query, "sales_order_id"));
    }

    private static string? Text(IQueryCollection query, string name) =>
        query.TryGetValue(name, out var values) && !string.IsNullOrWhiteSpace(values.ToString()) ? values.ToString() : null;
}
