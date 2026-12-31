// <copyright file="IntercompanyPackageTables.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The sheets of a stored package: the sheet name and its rows, the first one being the heading. Column headings are field codes,
/// the labels belong to the client.
/// </summary>
public static class IntercompanyPackageTables
{
    private const string Total = "TOTAL";

    private static readonly string[] CashTotals = ["operating", "investing", "financing", "fx_effect", "net_change", "opening_cash", "closing_cash", "unreconciled"];

    private static readonly string[] ShareholdingColumns = ["member_tenant_id", "name", "holder_tenant_id", "direct_percentage", "effective_percentage", "voting_percentage", "consolidation_method", "consolidation_share", "currency"];

    private static readonly string[] NciColumns = ["member_tenant_id", "name", "nci_percentage", "nci_opening", "nci_profit", "nci_net_assets"];

    private static readonly string[] ReconciliationColumns = ["mapping_type", "entity_a_name", "balance_a", "entity_b_name", "balance_b", "difference", "tolerance", "is_reconciled"];

    private static readonly string[] EntryColumns = ["elimination_type", "description", "reference"];

    private static readonly string[] LineColumns = ["line_number", "entity_tenant_id", "account_code", "debit", "credit", "pre_elimination_amount", "post_elimination_amount"];

    private static readonly string[] AmountColumns = ["standalone", "eliminations", "consolidated"];

    /// <summary>Builds the sheets.</summary>
    /// <param name="payload">The stored payload.</param>
    /// <returns>The sheets.</returns>
    public static IReadOnlyList<(string Name, IReadOnlyList<IReadOnlyList<string>> Rows)> Build(JsonElement payload) =>
    [
        ("balance_sheet", StatementRows(payload.GetProperty("balance_sheet"))),
        ("income_statement", StatementRows(payload.GetProperty("income_statement"))),
        ("cash_flow", CashFlowRows(payload.GetProperty("cash_flow"))),
        ("shareholdings", Table(payload.GetProperty("shareholdings").GetProperty("rows"), ShareholdingColumns)),
        ("nci_schedule", Table(payload.GetProperty("nci_schedule").GetProperty("rows"), NciColumns)),
        ("reciprocal_reconciliation", Table(payload.GetProperty("reciprocal_reconciliation").GetProperty("rows"), ReconciliationColumns)),
        ("elimination_ledger", Journal(payload.GetProperty("elimination_ledger").GetProperty("entries"))),
    ];

    private static string Text(JsonElement row, string column) =>
        !row.TryGetProperty(column, out var value) || value.ValueKind == JsonValueKind.Null
            ? string.Empty
            : value.ToString();

    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP004:Don't ignore created IDisposable", Justification = "The array enumerator is a struct whose Dispose is a no-op; foreach disposes it.")]
    private static List<IReadOnlyList<string>> Table(JsonElement rows, IReadOnlyList<string> columns) =>
        [columns, .. rows.EnumerateArray().Select(row => (IReadOnlyList<string>)[.. columns.Select(c => Text(row, c))])];

    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP004:Don't ignore created IDisposable", Justification = "The array enumerator is a struct whose Dispose is a no-op; foreach disposes it.")]
    private static List<IReadOnlyList<string>> StatementRows(JsonElement statement)
    {
        var rows = new List<IReadOnlyList<string>> { new[] { "section", "account_code", "account_name", "standalone", "eliminations", "consolidated" } };
        foreach (var section in statement.GetProperty("sections").EnumerateArray())
        {
            var code = Text(section, "code");
            rows.AddRange(section.GetProperty("lines").EnumerateArray()
                .Select(line => (IReadOnlyList<string>)[code, Text(line, "account_code"), Text(line, "account_name"), .. AmountColumns.Select(c => Text(line, c))]));
            rows.Add([code, Total, string.Empty, Text(section, "total_standalone"), Text(section, "total_eliminations"), Text(section, "total")]);
        }

        return rows;
    }

    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP004:Don't ignore created IDisposable", Justification = "The array enumerator is a struct whose Dispose is a no-op; foreach disposes it.")]
    private static List<IReadOnlyList<string>> CashFlowRows(JsonElement flow)
    {
        var rows = new List<IReadOnlyList<string>> { new[] { "code", "section", "amount" } };
        rows.AddRange(flow.GetProperty("lines").EnumerateArray().Select(line => (IReadOnlyList<string>)[Text(line, "code"), Text(line, "section"), Text(line, "amount")]));
        rows.AddRange(CashTotals.Select(key => (IReadOnlyList<string>)[key, "total", Text(flow, key)]));
        return rows;
    }

    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP004:Don't ignore created IDisposable", Justification = "The array enumerator is a struct whose Dispose is a no-op; foreach disposes it.")]
    private static List<IReadOnlyList<string>> Journal(JsonElement entries)
    {
        var rows = new List<IReadOnlyList<string>> { new[] { "elimination_type", "description", "reference", "line_number", "entity_tenant_id", "account_code", "debit", "credit", "pre_elimination_amount", "post_elimination_amount" } };
        foreach (var entry in entries.EnumerateArray())
        {
            rows.AddRange(entry.GetProperty("lines").EnumerateArray()
                .Select(line => (IReadOnlyList<string>)[.. EntryColumns.Select(c => Text(entry, c)), .. LineColumns.Select(c => Text(line, c))]));
        }

        return rows;
    }
}
