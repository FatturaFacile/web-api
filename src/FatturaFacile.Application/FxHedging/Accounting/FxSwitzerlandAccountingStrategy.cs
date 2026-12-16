// <copyright file="FxSwitzerlandAccountingStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.Accounting;

/// <summary>
/// Switzerland: Swiss GAAP FER 27 and Art. 960b CO (Laravel "ChEstvSafeHarbourInterestFer27Strategy", the accounting part; the safe harbour check
/// belongs to the cash pool slices). Derivatives are measured at market value when an active market exists (Art. 960b para. 1 CO); without one the
/// lower of cost or market applies (para. 2), so a speculative derivative without observable market points is carried at no more than zero (losses
/// recognised, gains disclosed as unrecognised). A hedging derivative follows the hedged item under FER 27: the effective portion is deferred in a
/// balance sheet account until the hedged transaction is recognised.
/// </summary>
public sealed class FxSwitzerlandAccountingStrategy : FxAccountingStrategy
{
    /// <inheritdoc/>
    public override string Standard => "FER27";

    /// <inheritdoc/>
    public override decimal CarryingAmount(string purpose, decimal fairValue, bool observableMarket)
    {
        var carriedAtZero = string.Equals(purpose, FxHedgePurposes.SpeculativeNonHedge, StringComparison.Ordinal) && !observableMarket && fairValue > 0m;
        return carriedAtZero ? 0m : FxFormat.Money(fairValue);
    }

    /// <inheritdoc/>
    public override IReadOnlyDictionary<string, object?> Disclosure(IReadOnlyList<FxDisclosureRow> derivatives, int year)
    {
        ArgumentNullException.ThrowIfNull(derivatives);
        var positive = 0m;
        var negative = 0m;
        var notional = new SortedDictionary<string, decimal>(StringComparer.Ordinal);
        var unrecognised = 0m;
        var deferred = 0m;
        foreach (var row in derivatives)
        {
            if (row.FairValue < 0m)
            {
                negative += row.FairValue;
            }
            else
            {
                positive += row.FairValue;
            }

            var pair = row.BuyCurrency + "/" + row.SellCurrency;
            notional[pair] = notional.GetValueOrDefault(pair) + row.NotionalAmount;
            unrecognised += row.FairValue - row.CarryingAmount;
            if (string.Equals(row.HedgePurpose, FxHedgePurposes.CashFlowHedge, StringComparison.Ordinal))
            {
                deferred += row.ReserveClosing;
            }
        }

        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["standard"] = "Swiss GAAP FER 27",
            ["legal_reference"] = "Art. 960b CO; Art. 959c para. 2 CO; Swiss GAAP FER 27",
            ["year"] = year,
            ["derivatives"] = derivatives,
            ["positive_replacement_value_total"] = FxFormat.Money(positive),
            ["negative_replacement_value_total"] = FxFormat.Money(negative),
            ["net_replacement_value_total"] = FxFormat.Money(positive + negative),
            ["contract_volume_by_pair"] = notional.ToDictionary(p => p.Key, p => FxFormat.Money(p.Value), StringComparer.Ordinal),
            ["unrecognised_gains"] = FxFormat.Money(unrecognised),
            ["deferred_hedge_result"] = FxFormat.Money(deferred),
            ["measurement_basis"] = new Dictionary<string, object?>(StringComparer.Ordinal) { ["market_value"] = "Art. 960b para. 1 CO", ["lower_of_cost_or_market"] = "Art. 960b para. 2 CO" },
        };
    }

    /// <inheritdoc/>
    protected override void CashFlowHedge(FxEntryBuilder builder, FxValuationContext context)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(context);
        _ = builder.Credit("deferred_hedge_result", context.EffectiveChange, context.Description);
        _ = builder.Result(context.IneffectiveChange, context.Description);
    }

    /// <inheritdoc/>
    protected override IReadOnlyList<FxEntryLine> RecycleCashFlowHedge(decimal reserveShare, FxSettlementContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return new FxEntryBuilder()
            .Debit("deferred_hedge_result", reserveShare, context.Description)
            .Credit("realized_fx_result", reserveShare, context.Description)
            .Lines;
    }
}
