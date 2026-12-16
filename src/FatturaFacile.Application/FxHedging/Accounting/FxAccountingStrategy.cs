// <copyright file="FxAccountingStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.Accounting;

/// <summary>
/// What both jurisdictions share in the accounting of derivatives (Laravel "AbstractDerivativeComplianceStrategy"): the position of the derivative,
/// the speculative and fair value hedge treatment, and the cash settlement. The cash flow hedge, where the effective portion goes, is the point
/// where the standards differ.
/// </summary>
public abstract class FxAccountingStrategy
{
    /// <summary>Gets the code of the accounting standard that governs the valuation (OIC32, FER27).</summary>
    public abstract string Standard { get; }

    /// <summary>Gets what the books show for a derivative of a fair value; a standard may recognise less than the fair value.</summary>
    /// <param name="purpose">The accounting designation.</param>
    /// <param name="fairValue">The fair value.</param>
    /// <param name="observableMarket">Whether the market is observable.</param>
    /// <returns>The carrying amount.</returns>
    public abstract decimal CarryingAmount(string purpose, decimal fairValue, bool observableMarket);

    /// <summary>Validates an intercompany interest rate against the safe harbour of the jurisdiction (Laravel "validateIntercompanyRate").</summary>
    /// <param name="input">The rate and its context.</param>
    /// <returns>The verdict.</returns>
    public abstract FxSafeHarbourVerdict ValidateIntercompanyRate(FxRateCheck input);

    /// <summary>Gets the withholding tax on the interest of an intercompany financing paid to a company of a jurisdiction (Laravel "withholdingOnIntercompanyInterest").</summary>
    /// <param name="grossInterest">The gross interest.</param>
    /// <param name="payeeJurisdiction">The jurisdiction of the company that receives the interest.</param>
    /// <param name="associatedCompany">Whether the companies are associated (the EU interest directive and the EU-CH agreement apply).</param>
    /// <returns>The rate and the tax.</returns>
    public abstract FxWithholding WithholdingOnIntercompanyInterest(decimal grossInterest, string payeeJurisdiction, bool associatedCompany);

    /// <summary>Gets the withholding tax on the income of a security (Laravel "withholdingOnSecurityIncome").</summary>
    /// <param name="assetClass">The asset class of the security.</param>
    /// <param name="grossIncome">The gross income.</param>
    /// <returns>The rate and the tax.</returns>
    public abstract FxWithholding WithholdingOnSecurityIncome(string assetClass, decimal grossIncome);

    /// <summary>Builds the structured data of the notes from the derivative rows of the year.</summary>
    /// <param name="derivatives">The derivative rows.</param>
    /// <param name="year">The year.</param>
    /// <returns>The disclosure.</returns>
    public abstract IReadOnlyDictionary<string, object?> Disclosure(IReadOnlyList<FxDisclosureRow> derivatives, int year);

    /// <summary>Builds the entries of a revaluation.</summary>
    /// <param name="context">The change of the valuation.</param>
    /// <returns>The lines, empty when the carrying amount did not change.</returns>
    public IReadOnlyList<FxEntryLine> ValuationEntries(FxValuationContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var delta = context.NewCarrying - context.PreviousCarrying;
        if (FxFormat.Money(delta) == 0m)
        {
            return [];
        }

        var builder = new FxEntryBuilder().Position(context.PreviousCarrying, context.NewCarrying, context.Description);
        switch (context.Purpose)
        {
            case FxHedgePurposes.FairValueHedge:
                // The change of the derivative goes to the income statement and so does the opposite change of the hedged item.
                _ = builder.Result(delta, context.Description);
                _ = builder.Credit("hedged_item_adjustment", context.EffectiveChange, context.Description);
                _ = builder.Result(-context.EffectiveChange, context.Description);
                break;
            case FxHedgePurposes.CashFlowHedge:
                CashFlowHedge(builder, context);
                break;
            default:
                _ = builder.Result(delta, context.Description);
                break;
        }

        return builder.Lines;
    }

    /// <summary>Builds the entries of the cash settlement of a share of a derivative.</summary>
    /// <param name="context">The settlement.</param>
    /// <returns>The lines.</returns>
    public virtual IReadOnlyList<FxEntryLine> SettlementEntries(FxSettlementContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var carrying = context.CarryingAmount * context.Share;
        var cash = FxFormat.Money(context.CashResult);
        var builder = new FxEntryBuilder().Release(carrying, context.Description);
        _ = builder.Debit("bank_clearing", cash, context.Description);

        // The difference between the cash settled and the carrying amount released is a realised result.
        _ = builder.Credit("realized_fx_result", cash - FxFormat.Money(carrying), context.Description);
        return builder.Lines;
    }

    /// <summary>Builds the release of the hedge reserve (or the deferred hedge result) to the income statement when the hedged cash flow occurs.</summary>
    /// <param name="context">The settlement.</param>
    /// <returns>The lines, empty when there is nothing to release.</returns>
    public IReadOnlyList<FxEntryLine> RecyclingEntries(FxSettlementContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var amount = context.EffectivePortion * context.Share;
        var none = FxFormat.Money(amount) == 0m;
        return none
            ? []
            : context.Purpose switch
            {
                FxHedgePurposes.CashFlowHedge => RecycleCashFlowHedge(amount, context),
                FxHedgePurposes.FairValueHedge => new FxEntryBuilder()
                    .Debit("hedged_item_adjustment", amount, context.Description)
                    .Credit("realized_fx_result", amount, context.Description)
                    .Lines,
                _ => [],
            };
    }

    /// <summary>Books where the effective portion of a cash flow hedge goes.</summary>
    /// <param name="builder">The entry.</param>
    /// <param name="context">The change of the valuation.</param>
    protected abstract void CashFlowHedge(FxEntryBuilder builder, FxValuationContext context);

    /// <summary>Builds the release of the reserve of a cash flow hedge.</summary>
    /// <param name="reserveShare">The share of the reserve to release.</param>
    /// <param name="context">The settlement.</param>
    /// <returns>The lines.</returns>
    protected abstract IReadOnlyList<FxEntryLine> RecycleCashFlowHedge(decimal reserveShare, FxSettlementContext context);
}
