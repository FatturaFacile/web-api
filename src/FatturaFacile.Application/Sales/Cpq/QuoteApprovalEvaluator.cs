// <copyright file="QuoteApprovalEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Hierarchical approval of non-standard discounts (Laravel "QuoteApprovalEvaluator", evaluation part). The active tiers of the
/// company are ordered by level; a quote breaches a tier when a line discount or the global discount is above its limit or the
/// gross margin is below its minimum, and it then needs the approval of the highest level breached and of every level below.
/// </summary>
/// <param name="tiers">The approval tiers.</param>
/// <param name="requests">The approval requests.</param>
/// <param name="lines">The lines of the quotes.</param>
public sealed class QuoteApprovalEvaluator(
    IRepository<QuoteApprovalTier> tiers,
    IRepository<QuoteApprovalRequest> requests,
    QuoteLineStore lines)
{
    /// <summary>
    /// Formats a figure with two decimals, as the thresholds are reported.
    /// </summary>
    /// <param name="value">The figure.</param>
    /// <returns>The text.</returns>
    public static string Format(decimal value) => MarginCalculator.Round2(value).ToString("0.00", CultureInfo.InvariantCulture);

    /// <summary>
    /// Evaluates a quote: the levels it breaches with the thresholds that triggered them.
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The evaluation, with no breach when the quote is within standard terms.</returns>
    public Task<QuoteApprovalEvaluation> EvaluateAsync(Quote quote, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        return EvaluateCoreAsync(quote, cancellationToken);
    }

    /// <summary>
    /// Tells whether the quote may be sent to the customer, signed or accepted: it needs no approval, or every level it needs
    /// has approved it and none is pending or rejected.
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when cleared.</returns>
    public Task<bool> IsClearedAsync(Quote quote, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        return IsClearedCoreAsync(quote, cancellationToken);
    }

    private async Task<IReadOnlyList<QuoteApprovalTier>> ActiveTiersAsync(CancellationToken cancellationToken)
    {
        var rows = await tiers.ListAsync(t => t.IsActive, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(t => t.Level)];
    }

    private async Task<QuoteApprovalEvaluation> EvaluateCoreAsync(Quote quote, CancellationToken cancellationToken)
    {
        var active = await ActiveTiersAsync(cancellationToken).ConfigureAwait(false);
        var items = await lines.ListAsync(quote.Id, cancellationToken).ConfigureAwait(false);
        var marginLines = QuoteMarginLines.From(items);
        var figures = MarginCalculator.Calculate(marginLines).Totals;
        var maxLine = marginLines.Select(l => MarginCalculator.Round2(l.DiscountPercentage)).DefaultIfEmpty(0m).Max();
        var effective = figures.ListTotal > 0m ? MarginCalculator.Round2((1m - (figures.NetTotal / figures.ListTotal)) * 100m) : 0m;
        List<QuoteApprovalBreach> breaches = [];
        foreach (var tier in active)
        {
            List<QuoteApprovalTrigger> triggers = [];
            if (tier.MaxLineDiscountPercent is { } lineLimit && maxLine > MarginCalculator.Round2(lineLimit))
            {
                triggers.Add(new QuoteApprovalTrigger(QuoteApprovalTrigger.MaxLineDiscount, Format(lineLimit), Format(maxLine)));
            }

            if (tier.MaxGlobalDiscountPercent is { } globalLimit && effective > MarginCalculator.Round2(globalLimit))
            {
                triggers.Add(new QuoteApprovalTrigger(QuoteApprovalTrigger.MaxGlobalDiscount, Format(globalLimit), Format(effective)));
            }

            if (tier.MinMarginPercent is { } marginLimit && figures.MarginPercent is { } margin && margin < MarginCalculator.Round2(marginLimit))
            {
                triggers.Add(new QuoteApprovalTrigger(QuoteApprovalTrigger.MinMargin, Format(marginLimit), Format(margin)));
            }

            if (triggers.Count > 0)
            {
                breaches.Add(new QuoteApprovalBreach(tier.Level, tier.ApproverRole, triggers));
            }
        }

        return new QuoteApprovalEvaluation(breaches.Count == 0 ? 0 : breaches.Max(b => b.Level), breaches, figures);
    }

    private async Task<bool> IsClearedCoreAsync(Quote quote, CancellationToken cancellationToken)
    {
        var required = (await EvaluateCoreAsync(quote, cancellationToken).ConfigureAwait(false)).RequiredLevel;
        if (required == 0)
        {
            return true;
        }

        var decided = await requests.ListAsync(r => r.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false);
        if (decided.Any(r => !string.Equals(r.Status, QuoteApprovalStatuses.Approved, StringComparison.Ordinal)))
        {
            return false;
        }

        var approved = decided.Select(r => r.Level).ToHashSet();
        var active = await ActiveTiersAsync(cancellationToken).ConfigureAwait(false);
        return active.Where(t => t.Level <= required).All(t => approved.Contains(t.Level));
    }
}
