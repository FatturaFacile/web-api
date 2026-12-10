// <copyright file="AuditLedgerRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Reads the query string of the audit ledger endpoints.
/// </summary>
public static class AuditLedgerRequest
{
    /// <summary>
    /// Reads a query string value.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <param name="name">The name of the value.</param>
    /// <returns>The value, or <see langword="null"/> when it is absent or blank.</returns>
    public static string? Value(IQueryCollection query, string name)
    {
        ArgumentNullException.ThrowIfNull(query);
        return query.TryGetValue(name, out var values) && !string.IsNullOrWhiteSpace(values.ToString()) ? values.ToString().Trim() : null;
    }

    /// <summary>
    /// Reads the window and the filters of a search.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters.</returns>
    public static AuditFilterInput Filters(IQueryCollection query) =>
        new(
            Value(query, "from"),
            Value(query, "to"),
            Value(query, "actor"),
            Value(query, "action"),
            Value(query, "resource_type"),
            Value(query, "company_id"),
            Value(query, "channel"),
            Value(query, "category"),
            Value(query, "ip"));
}
