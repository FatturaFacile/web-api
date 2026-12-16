// <copyright file="FxAccountRoles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The posting roles a company maps to its own ledger accounts (Laravel "HedgingAccountRole").</summary>
public static class FxAccountRoles
{
    /// <summary>Gets every role.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        "derivative_asset",
        "derivative_liability",
        "cash_flow_hedge_reserve",
        "deferred_hedge_result",
        "deferred_tax_liability",
        "derivative_gain",
        "derivative_loss",
        "hedged_item_adjustment",
        "realized_fx_result",
        "bank_clearing",
        "interest_income_intercompany",
        "interest_expense_intercompany",
        "withholding_tax_receivable",
        "withholding_tax_payable",
    ];
}
