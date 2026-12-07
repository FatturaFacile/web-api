// <copyright file="DividendEliminator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Eliminates the dividends paid inside the group in the fiscal year: the dividend income of the receiver is cleared against the equity
/// account of the payer that carries the dividend. A dividend whose accounts have no balance in the run raises a warning.
/// </summary>
public static class DividendEliminator
{
    /// <summary>
    /// Posts the elimination of every dividend.
    /// </summary>
    /// <param name="workspace">The workspace of the run.</param>
    public static void Apply(ConsolidationWorkspace workspace)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        foreach (var dividend in workspace.Inputs.Dividends)
        {
            var income = workspace.BalanceOf(dividend.ReceiverTenantId, dividend.IncomeAccountId);
            var equity = workspace.BalanceOf(dividend.PayerTenantId, dividend.EquityAccountId);
            if (income is null || equity is null)
            {
                workspace.Warn("The dividend of " + workspace.NameOf(dividend.PayerTenantId) + " to " + workspace.NameOf(dividend.ReceiverTenantId) + " has no balance on its accounts: it is not eliminated.");
                continue;
            }

            _ = workspace.Post(
                ConsolidationVocabulary.AdjustmentDividend,
                relationId: null,
                dividend.ReceiverTenantId,
                "Elimination of the dividend of " + workspace.NameOf(dividend.PayerTenantId) + " to " + workspace.NameOf(dividend.ReceiverTenantId),
                [
                    new AdjustmentLineSpec(dividend.ReceiverTenantId, income.AccountCode, income.AccountName, income.AccountType, dividend.Amount),
                    new AdjustmentLineSpec(dividend.PayerTenantId, equity.AccountCode, equity.AccountName, equity.AccountType, -dividend.Amount),
                ]);
        }
    }
}
