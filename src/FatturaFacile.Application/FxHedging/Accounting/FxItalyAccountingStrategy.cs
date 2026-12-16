// <copyright file="FxItalyAccountingStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.Accounting;

/// <summary>
/// Italy: OIC 32 and art. 2426 co. 1 n. 11-bis c.c. (Laravel "ItOic32StrumentiFinanziariDerivatiStrategy"). Derivatives are measured at fair value.
/// A cash flow hedge books the effective portion to the equity reserve "Riserva per operazioni di copertura dei flussi finanziari attesi" (SP A.VII),
/// net of deferred taxes, and the ineffective portion to the income statement (D.18.d revaluations, D.19.d write-downs of derivative financial
/// instruments); the reserve is released to the income statement when the hedged cash flow occurs. A fair value hedge and a non-hedging derivative go
/// to D.18.d and D.19.d. The notes (art. 2427-bis c.c.) report notional, fair value, hierarchy level, underlying and the movement of the reserve.
/// </summary>
public sealed class FxItalyAccountingStrategy : FxAccountingStrategy
{
    private const decimal Percent = 100m;

    /// <inheritdoc/>
    public override string Standard => "OIC32";

    /// <inheritdoc/>
    public override decimal CarryingAmount(string purpose, decimal fairValue, bool observableMarket) => FxFormat.Money(fairValue);

    /// <inheritdoc/>
    public override IReadOnlyDictionary<string, object?> Disclosure(IReadOnlyList<FxDisclosureRow> derivatives, int year)
    {
        ArgumentNullException.ThrowIfNull(derivatives);
        var assets = 0m;
        var liabilities = 0m;
        var notional = new SortedDictionary<string, decimal>(StringComparer.Ordinal);
        var levels = new Dictionary<string, int>(StringComparer.Ordinal) { ["level_1"] = 0, ["level_2"] = 0, ["level_3"] = 0 };
        var opening = 0m;
        var increase = 0m;
        var release = 0m;
        var closing = 0m;
        foreach (var row in derivatives)
        {
            if (row.FairValue < 0m)
            {
                liabilities += row.FairValue;
            }
            else
            {
                assets += row.FairValue;
            }

            var pair = row.BuyCurrency + "/" + row.SellCurrency;
            notional[pair] = notional.GetValueOrDefault(pair) + row.NotionalAmount;
            levels[row.HierarchyLevel] = levels.GetValueOrDefault(row.HierarchyLevel) + 1;
            if (string.Equals(row.HedgePurpose, FxHedgePurposes.CashFlowHedge, StringComparison.Ordinal))
            {
                opening += row.ReserveOpening;
                if (row.ReserveMovement < 0m)
                {
                    release += row.ReserveMovement;
                }
                else
                {
                    increase += row.ReserveMovement;
                }

                closing += row.ReserveClosing;
            }
        }

        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["standard"] = "OIC 32",
            ["legal_reference"] = "art. 2426 co. 1 n. 11-bis c.c.; art. 2427-bis c.c.; OIC 32",
            ["year"] = year,
            ["derivatives"] = derivatives,
            ["positive_fair_value_total"] = FxFormat.Money(assets),
            ["negative_fair_value_total"] = FxFormat.Money(liabilities),
            ["net_fair_value_total"] = FxFormat.Money(assets + liabilities),
            ["notional_by_pair"] = notional.ToDictionary(p => p.Key, p => FxFormat.Money(p.Value), StringComparer.Ordinal),
            ["fair_value_hierarchy"] = levels,
            ["cash_flow_hedge_reserve"] = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["balance_sheet_reference"] = "SP A.VII",
                ["opening"] = FxFormat.Money(opening),
                ["increase"] = FxFormat.Money(increase),
                ["release"] = FxFormat.Money(release),
                ["closing"] = FxFormat.Money(closing),
                ["deferred_tax_rate"] = FxHedgingDefaults.ItalyReserveDeferredTaxRate,
                ["deferred_tax_on_closing"] = FxFormat.Money(closing * (FxHedgingDefaults.ItalyReserveDeferredTaxRate / Percent)),
            },
            ["income_statement_references"] = new Dictionary<string, object?>(StringComparer.Ordinal) { ["revaluations"] = "CE D.18.d", ["write_downs"] = "CE D.19.d" },
        };
    }

    /// <inheritdoc/>
    public override FxSafeHarbourVerdict ValidateIntercompanyRate(FxRateCheck input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return new FxSafeHarbourVerdict(
            FxSafeHarbourStatuses.NotApplicable,
            FxFormat.Round(input.AppliedRatePercent, FxFormat.PercentDecimals),
            ReferenceRate: null,
            Delta: null,
            HiddenDistributionBase: 0m,
            WithholdingTaxRate: 0m,
            WithholdingTaxAmount: 0m,
            WithholdingTaxGrossedUp: 0m,
            MessageCode: "it_no_safe_harbour",
            CircularReference: null);
    }

    /// <inheritdoc/>
    public override FxWithholding WithholdingOnIntercompanyInterest(decimal grossInterest, string payeeJurisdiction, bool associatedCompany)
    {
        ArgumentNullException.ThrowIfNull(payeeJurisdiction);
        var rate = 0m;
        var code = "it_interest_resident_no_withholding";
        if (!string.Equals(payeeJurisdiction, FxHedgingDefaults.Italy, StringComparison.OrdinalIgnoreCase))
        {
            code = associatedCompany ? "it_interest_associated_directive" : "it_interest_non_resident_26";
            rate = associatedCompany ? 0m : FxHedgingDefaults.ItalyNonResidentInterestWithholding;
        }

        return new FxWithholding(FxFormat.Round(rate, FxFormat.MoneyDecimals), FxFormat.Money(grossInterest * (rate / Percent)), code);
    }

    /// <inheritdoc/>
    public override FxWithholding WithholdingOnSecurityIncome(string assetClass, decimal grossIncome)
    {
        ArgumentNullException.ThrowIfNull(assetClass);
        var rate = string.Equals(assetClass, FxAssetClasses.GovernmentBond, StringComparison.Ordinal)
            ? FxHedgingDefaults.ItalyGovernmentBondWithholding
            : FxHedgingDefaults.ItalyOtherSecuritiesWithholding;
        return new FxWithholding(FxFormat.Round(rate, FxFormat.MoneyDecimals), FxFormat.Money(grossIncome * (rate / Percent)), "it_securities_" + assetClass);
    }

    /// <inheritdoc/>
    protected override void CashFlowHedge(FxEntryBuilder builder, FxValuationContext context)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(context);
        var tax = context.EffectiveChange * (FxHedgingDefaults.ItalyReserveDeferredTaxRate / Percent);
        var net = context.EffectiveChange - FxFormat.Money(tax);
        _ = builder.Credit("cash_flow_hedge_reserve", net, context.Description);
        _ = builder.Credit("deferred_tax_liability", tax, context.Description);
        _ = builder.Result(context.IneffectiveChange, context.Description);
    }

    /// <inheritdoc/>
    protected override IReadOnlyList<FxEntryLine> RecycleCashFlowHedge(decimal reserveShare, FxSettlementContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var tax = FxFormat.Money(reserveShare * (FxHedgingDefaults.ItalyReserveDeferredTaxRate / Percent));
        var net = reserveShare - tax;
        return new FxEntryBuilder()
            .Debit("cash_flow_hedge_reserve", net, context.Description)
            .Debit("deferred_tax_liability", tax, context.Description)
            .Credit("realized_fx_result", reserveShare, context.Description)
            .Lines;
    }
}
