// <copyright file="LedgerTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>The committed and actual cost of a project in the company currency, in total and by task.</summary>
/// <param name="Actual">The actual cost of the project.</param>
/// <param name="Committed">The committed cost of the project.</param>
/// <param name="Nodes">The actual and committed cost by task.</param>
public sealed record LedgerTotals(decimal Actual, decimal Committed, IReadOnlyDictionary<Guid, (decimal Actual, decimal Committed)> Nodes)
{
    /// <summary>Adds up the lines of a ledger.</summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The totals.</returns>
    public static LedgerTotals Of(IEnumerable<PrjCostLedgerEntry> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var rows = lines.ToList();
        var nodes = rows
            .Where(l => l.WbsNodeId is not null)
            .GroupBy(l => l.WbsNodeId!.Value)
            .ToDictionary(g => g.Key, g => (g.Sum(l => l.BaseCurrencyActualAmount), g.Sum(l => l.BaseCurrencyCommittedAmount)));
        return new LedgerTotals(rows.Sum(l => l.BaseCurrencyActualAmount), rows.Sum(l => l.BaseCurrencyCommittedAmount), nodes);
    }
}
