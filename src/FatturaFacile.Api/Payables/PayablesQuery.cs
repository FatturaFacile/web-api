// <copyright file="PayablesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Payables;

/// <summary>
/// Reads single values of a query string for the payables endpoints.
/// </summary>
public static class PayablesQuery
{
    /// <summary>
    /// Reads one parameter.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <param name="key">The parameter name.</param>
    /// <returns>The raw value, or <see langword="null"/> when the parameter is absent.</returns>
    public static string? Value(IQueryCollection query, string key)
    {
        ArgumentNullException.ThrowIfNull(query);
        return query.TryGetValue(key, out var values) ? values.ToString() : null;
    }
}
