// <copyright file="BulkLabels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The readable name of a record.</summary>
public static class BulkLabels
{
    private static readonly string[] Columns = ["company_name", "first_name", "last_name", "sku", "code", "name", "asset_number", "invoice_number", "entry_number", "employee_number"];

    /// <summary>Builds the name from the identifying values.</summary>
    /// <param name="record">The record.</param>
    /// <returns>The name.</returns>
    public static string Of(BulkRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        var parts = Columns.Select(c => record.Values.GetValueOrDefault(c)).Where(v => !string.IsNullOrWhiteSpace(v)).ToList();
        return parts.Count == 0 ? record.Id.ToString("D") : string.Join(' ', parts);
    }
}
