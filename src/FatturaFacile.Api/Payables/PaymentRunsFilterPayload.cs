// <copyright file="PaymentRunsFilterPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payables;

namespace FatturaFacile.Api.Payables;

/// <summary>
/// Reads the filters of the payment run list from the query string.
/// </summary>
public static class PaymentRunsFilterPayload
{
    /// <summary>
    /// Reads the filters.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters, as the client sent them.</returns>
    public static PaymentRunsFilter Read(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new PaymentRunsFilter(
            PayablesQuery.Value(query, "status"),
            PayablesQuery.Value(query, "supplier_id"),
            PayablesQuery.Value(query, "per_page"),
            PayablesQuery.Value(query, "page"));
    }
}
