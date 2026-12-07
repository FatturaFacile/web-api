// <copyright file="UnrealisedProfitEliminator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Eliminates the unrealised profit of the intragroup transactions: the margin of the seller that is still in the group (the margin times
/// the remaining percentage, in the group currency) is cleared from the profit account of the seller and from the asset of the buyer. For a
/// fixed asset with a useful life and a depreciation account the depreciation that the extra cost caused so far (the straight line share of
/// the margin up to the end of the period) is taken back from the depreciation account. When the group recognises deferred taxes on the
/// unrealised profit, the tax on what is still eliminated is booked to the deferred tax account.
/// </summary>
public static class UnrealisedProfitEliminator
{
    private const decimal DaysPerYear = 365.25m;
    private const decimal Full = 100m;

    /// <summary>
    /// Posts the elimination of every transaction that has a margin.
    /// </summary>
    /// <param name="workspace">The workspace of the run.</param>
    public static void Apply(ConsolidationWorkspace workspace)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        foreach (var input in workspace.Inputs.Transactions)
        {
            var transaction = input.Transaction;
            if (transaction.MarginAmount is not > 0m)
            {
                continue;
            }

            var profit = workspace.BalanceOf(transaction.SellerTenantId, transaction.ProfitAccountId);
            var asset = workspace.BalanceOf(transaction.BuyerTenantId, transaction.AssetAccountId);
            if (profit is null || asset is null)
            {
                workspace.Warn("The transaction of " + workspace.NameOf(transaction.SellerTenantId) + " to " + workspace.NameOf(transaction.BuyerTenantId) + " has no balance on its accounts: its profit is not eliminated.");
                continue;
            }

            Eliminate(workspace, input, profit, asset);
        }
    }

    private static void Eliminate(ConsolidationWorkspace workspace, TransactionInput input, ConsolidationRunBalance profit, ConsolidationRunBalance asset)
    {
        var transaction = input.Transaction;
        var group = workspace.Inputs.Group;
        var unrealised = ConsolidationNumbers.Amount(transaction.MarginAmount!.Value * input.Rate * transaction.RemainingPercentage / Full);
        var depreciation = transaction.DepreciationAccountId is { } depreciationAccount ? workspace.BalanceOf(transaction.BuyerTenantId, depreciationAccount) : null;
        var release = depreciation is not null && string.Equals(transaction.AssetType, ConsolidationVocabulary.AssetFixed, StringComparison.Ordinal) && transaction.UsefulLifeYears is { } life
            ? ConsolidationNumbers.Amount(unrealised * Math.Min(1m, (workspace.Inputs.PeriodEnd.DayNumber - transaction.TransactionDate.DayNumber + 1m) / DaysPerYear / life))
            : 0m;
        var lines = new List<AdjustmentLineSpec>
        {
            new(transaction.SellerTenantId, profit.AccountCode, profit.AccountName, profit.AccountType, unrealised),
            new(transaction.BuyerTenantId, asset.AccountCode, asset.AccountName, asset.AccountType, release - unrealised),
        };
        if (depreciation is not null && release > 0m)
        {
            lines.Add(new AdjustmentLineSpec(transaction.BuyerTenantId, depreciation.AccountCode, depreciation.AccountName, depreciation.AccountType, -release));
        }

        if (group.DeferredTaxOnUnrealisedProfit && group.UnrealisedProfitTaxRate is { } rate and > 0m)
        {
            var tax = ConsolidationNumbers.Amount((unrealised - release) * rate / Full);
            lines.Add(ConsolidationSyntheticAccounts.Line(group, ConsolidationVocabulary.RoleDeferredTax, entityTenantId: null, tax));
            lines.Add(ConsolidationSyntheticAccounts.Line(group, ConsolidationVocabulary.RoleUnrealisedProfit, entityTenantId: null, -tax));
        }

        _ = workspace.Post(
            ConsolidationVocabulary.AdjustmentUnrealisedProfit,
            transaction.RelationId,
            transaction.SellerTenantId,
            "Elimination of the unrealised profit of " + workspace.NameOf(transaction.SellerTenantId) + " on " + transaction.AssetType + " sold to " + workspace.NameOf(transaction.BuyerTenantId),
            lines);
    }
}
