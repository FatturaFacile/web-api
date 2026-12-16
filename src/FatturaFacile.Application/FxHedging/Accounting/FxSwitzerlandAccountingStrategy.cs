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
    private const decimal Percent = 100m;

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
    public override FxSafeHarbourVerdict ValidateIntercompanyRate(FxRateCheck input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var applied = FxFormat.Round(input.AppliedRatePercent, FxFormat.PercentDecimals);
        const decimal taxRate = FxHedgingDefaults.SwissWithholdingTaxRate;
        var advance = string.Equals(input.Direction, FxSafeHarbourDirections.AdvanceToRelated, StringComparison.Ordinal);
        var limit = advance ? input.MinLendingRate : input.MaxBorrowingRate;
        if (!input.RateKnown || limit is not { } found)
        {
            return new FxSafeHarbourVerdict(
                FxSafeHarbourStatuses.MissingRate,
                applied,
                ReferenceRate: null,
                Delta: null,
                HiddenDistributionBase: 0m,
                WithholdingTaxRate: FxFormat.Money(taxRate),
                WithholdingTaxAmount: 0m,
                WithholdingTaxGrossedUp: 0m,
                MessageCode: "safe_harbour_rate_missing",
                CircularReference: input.CircularReference);
        }

        found = FxFormat.Round(found, FxFormat.PercentDecimals);

        // Seen from the Swiss company: a lender must reach the minimum, a borrower must not pay more than the maximum.
        var delta = advance ? applied - found : found - applied;
        if (delta >= -FxHedgingDefaults.SwissSafeHarbourTolerance)
        {
            return new FxSafeHarbourVerdict(
                FxSafeHarbourStatuses.Compliant,
                applied,
                found,
                FxFormat.Round(delta, FxFormat.PercentDecimals),
                HiddenDistributionBase: 0m,
                WithholdingTaxRate: FxFormat.Money(taxRate),
                WithholdingTaxAmount: 0m,
                WithholdingTaxGrossedUp: 0m,
                MessageCode: "safe_harbour_compliant",
                CircularReference: input.CircularReference);
        }

        var gap = Math.Abs(delta);
        var hiddenBase = FxFormat.Money(input.AveragePrincipal * (gap / Percent) * input.YearFraction);
        var tax = FxFormat.Money(hiddenBase * (taxRate / Percent));
        var grossedUp = FxFormat.Money(hiddenBase * (taxRate / (Percent - taxRate)));
        var code = advance ? "safe_harbour_breach_min_lending" : "safe_harbour_breach_max_borrowing";
        return new FxSafeHarbourVerdict(FxSafeHarbourStatuses.Breach, applied, found, FxFormat.Round(delta, FxFormat.PercentDecimals), hiddenBase, FxFormat.Money(taxRate), tax, grossedUp, code, input.CircularReference);
    }

    /// <inheritdoc/>
    public override FxWithholding WithholdingOnIntercompanyInterest(decimal grossInterest, string payeeJurisdiction, bool associatedCompany) =>

        // Interest on an intercompany loan at an arm's length rate is not subject to the withholding tax; only a hidden distribution is (see the safe harbour).
        new(0m, 0m, "ch_interest_intercompany_no_vt");

    /// <inheritdoc/>
    public override FxWithholding WithholdingOnSecurityIncome(string assetClass, decimal grossIncome)
    {
        ArgumentNullException.ThrowIfNull(assetClass);

        // Interest-bearing securities and equities alike bear the 35% Verrechnungssteuer (refundable).
        const decimal rate = FxHedgingDefaults.SwissWithholdingTaxRate;
        return new FxWithholding(FxFormat.Round(rate, FxFormat.MoneyDecimals), FxFormat.Money(grossIncome * (rate / Percent)), "ch_securities_vt");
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
