// <copyright file="ItemsFilterPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Receivables.Items;

namespace FatturaFacile.Api.Receivables;

/// <summary>
/// Reads the query string of the receivables endpoints into a <see cref="ReceivablesFilter"/>.
/// </summary>
public static class ItemsFilterPayload
{
    /// <summary>
    /// Reads the filters; absent parameters are left empty and invalid ones are reported by the validator.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The raw filters.</returns>
    public static ReceivablesFilter Read(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ReceivablesFilter(QueryGuids.Read(Value(query, "customer_id")), Value(query, "document_type"), Value(query, "currency"), Value(query, "status"))
        {
            Bucket = Value(query, "bucket"),
            OpenOnly = Value(query, "open_only"),
            DueFrom = Value(query, "due_from"),
            DueTo = Value(query, "due_to"),
            IssuedFrom = Value(query, "issued_from"),
            IssuedTo = Value(query, "issued_to"),
            ValueFrom = Value(query, "value_from"),
            ValueTo = Value(query, "value_to"),
            From = Value(query, "from"),
            To = Value(query, "to"),
        };
    }

    private static string? Value(IQueryCollection query, string key) => query.TryGetValue(key, out var values) ? values.ToString() : null;
}
