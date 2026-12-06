// <copyright file="OpenItemsFilterPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payables;

namespace FatturaFacile.Api.Payables;

/// <summary>
/// The query string of the open items list: supplier_id, status, kind, currency, due_from, due_to, as_of, search, only_payable,
/// skonto_eligible, per_page and page.
/// </summary>
public static class OpenItemsFilterPayload
{
    /// <summary>
    /// Reads the filters; absent parameters are left empty and invalid ones are reported by the validator.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The raw filters.</returns>
    public static OpenItemsFilter Read(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new OpenItemsFilter(
            PayablesQuery.Value(query, "supplier_id"),
            PayablesQuery.Value(query, "status"),
            PayablesQuery.Value(query, "kind"),
            PayablesQuery.Value(query, "currency"),
            PayablesQuery.Value(query, "due_from"),
            PayablesQuery.Value(query, "due_to"),
            PayablesQuery.Value(query, "as_of"),
            PayablesQuery.Value(query, "search"),
            PayablesQuery.Value(query, "only_payable"),
            PayablesQuery.Value(query, "skonto_eligible"),
            PayablesQuery.Value(query, "per_page"),
            PayablesQuery.Value(query, "page"));
    }
}
