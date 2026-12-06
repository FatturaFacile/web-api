// <copyright file="PayablesAgingFilterPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payables;

namespace FatturaFacile.Api.Payables;

/// <summary>
/// Reads the query string of the aging endpoints into a <see cref="PayablesAgingFilter"/>.
/// </summary>
public static class PayablesAgingFilterPayload
{
    /// <summary>
    /// Reads the filters; absent parameters are left empty and invalid ones are reported by the validator.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The raw filters.</returns>
    public static PayablesAgingFilter Read(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new PayablesAgingFilter(
            PayablesQuery.Value(query, "as_of"),
            PayablesQuery.Value(query, "supplier_id"),
            PayablesQuery.Value(query, "currency"),
            PayablesQuery.Value(query, "detail"),
            PayablesQuery.Value(query, "locale"));
    }
}
