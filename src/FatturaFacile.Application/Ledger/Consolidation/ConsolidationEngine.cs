// <copyright file="ConsolidationEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Consolidates a group for a period: translates the balances of the members into the group currency, then eliminates the intercompany
/// balances, the investments with the goodwill, the dividends and the unrealised profit, in that order. The result is the balances and
/// adjustments of a run, the warnings and the totals; nothing is saved here.
/// </summary>
public static class ConsolidationEngine
{
    /// <summary>
    /// Consolidates the inputs.
    /// </summary>
    /// <param name="runId">The run the rows belong to.</param>
    /// <param name="inputs">The inputs.</param>
    /// <returns>The outcome.</returns>
    public static ConsolidationOutcome Compute(Guid runId, ConsolidationInputs inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        var workspace = new ConsolidationWorkspace(runId, inputs);
        MemberBalanceBuilder.Build(workspace);
        IntercompanyEliminator.Apply(workspace);
        InvestmentEliminator.Apply(workspace);
        DividendEliminator.Apply(workspace);
        UnrealisedProfitEliminator.Apply(workspace);
        var movements = ConsolidatedMovements.Build(workspace.Balances, workspace.Adjustments.SelectMany(a => a.Lines));
        return new ConsolidationOutcome(workspace.Balances, workspace.Adjustments, workspace.Warnings, ConsolidationTotals.Build(movements));
    }
}
