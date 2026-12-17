// <copyright file="WipValuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Domain.ManufacturingCosting;

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>Values the work in progress at production cost: direct costs plus the industrial overhead absorbed, never general, administrative
/// or commercial expenses. Both statutory standards follow this rule.</summary>
public static class WipValuer
{
    /// <summary>Values the share of the production cost of an order that is still in progress.</summary>
    /// <param name="ledger">The ledger.</param>
    /// <returns>The amounts.</returns>
    public static WipAmounts Value(ProductionOrderCostLedger ledger)
    {
        ArgumentNullException.ThrowIfNull(ledger);
        var direct = ledger.ActualMaterialCost + ledger.ActualLaborCost + ledger.ActualMachineCost + ledger.ActualSubcontractingCost;
        var production = direct + ledger.AppliedOverheadCost;
        var wip = Math.Max(ledger.CurrentWipBalance, 0m);
        var share = production > 0m ? Math.Min(1m, wip / production) : 0m;
        return new(
            Share(direct), Share(ledger.AppliedOverheadCost), Share(production * CostingContract.ExcludedNonProductionRate), Share(production), 0m, Share(production), LedgerContract.Amount(wip));

        decimal Share(decimal amount) => LedgerContract.Amount(amount * share);
    }
}
