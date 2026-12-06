// <copyright file="PayableBatchesFilterPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payables;

namespace FatturaFacile.Api.Payables;

/// <summary>
/// Reads the query string of the batch list endpoint into a <see cref="PayableBatchesFilter"/>.
/// </summary>
public static class PayableBatchesFilterPayload
{
    /// <summary>
    /// Reads the filters; absent parameters are left empty and invalid ones are reported by the validator.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The raw filters.</returns>
    public static PayableBatchesFilter Read(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new PayableBatchesFilter(
            PayablesQuery.Value(query, "status"),
            PayablesQuery.Value(query, "per_page"),
            PayablesQuery.Value(query, "page"));
    }
}
