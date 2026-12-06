// <copyright file="PayableItemsFilterPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payables;

namespace FatturaFacile.Api.Payables;

/// <summary>
/// Reads the query string of the payable items endpoint into a <see cref="PayableItemsFilter"/>.
/// </summary>
public static class PayableItemsFilterPayload
{
    /// <summary>
    /// Reads the filters; absent parameters are left empty and invalid ones are reported by the validator.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The raw filters.</returns>
    public static PayableItemsFilter Read(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new PayableItemsFilter(
            PayablesQuery.Value(query, "supplier_id"),
            PayablesQuery.Value(query, "status"),
            PayablesQuery.Value(query, "document_type"),
            PayablesQuery.Value(query, "currency"),
            PayablesQuery.Value(query, "due_from"),
            PayablesQuery.Value(query, "due_to"),
            PayablesQuery.Value(query, "skonto_only"),
            PayablesQuery.Value(query, "open_only"),
            PayablesQuery.Value(query, "search"),
            PayablesQuery.Value(query, "per_page"),
            PayablesQuery.Value(query, "page"));
    }
}
