// <copyright file="SubscriptionIndexer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The annual price indexation of the recurring fees on the ISTAT FOI or BFS LIK series (Laravel "IndexationService"):
/// variation % = (index of the reference month / index of the base month - 1) x 100, applied % = variation % x the contractual ratio,
/// never below 0 and capped at the contractual maximum. The adjustment multiplies the price factor of the recurring lines, so the next
/// invoices bill the indexed fee. Each cycle is indexed once. The caller saves.
/// </summary>
/// <param name="indices">The inflation indices.</param>
/// <param name="adjustments">The adjustments.</param>
/// <param name="book">The books of the subscriptions.</param>
/// <param name="calendar">The calendar of the active company.</param>
public sealed class SubscriptionIndexer(
    IRepository<InflationIndex> indices,
    IRepository<IndexationAdjustment> adjustments,
    SubscriptionBook book,
    ITenantCalendar calendar)
{
    private static readonly JsonSerializerOptions SheetOptions = new(JsonSerializerDefaults.Web) { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Computes the recalculation sheet of the adjustment at a day, without saving it.</summary>
    /// <param name="context">The subscription.</param>
    /// <param name="effectiveDate">The day the adjustment takes effect, or <see langword="null"/> for the next indexation day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sheet.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The subscription has no clause, or an index is missing.</exception>
    public Task<IndexationSheetDto> PreviewAsync(SubscriptionContext context, DateOnly? effectiveDate, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return RunAsync();

        async Task<IndexationSheetDto> RunAsync()
        {
            var subscription = context.Subscription;
            var type = subscription.IndexationType ?? throw SubscriptionBillingErrors.NoIndexationClause();
            var effective = effectiveDate ?? subscription.NextIndexationDate ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            var baseMonth = MonthStart(subscription.IndexationBaseMonth ?? subscription.StartDate);
            var baseIndex = (await indices.ListAsync(i => i.IndexType == type && i.ReferenceMonth == baseMonth, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
                ?? throw SubscriptionBillingErrors.BaseIndexMissing(type, Month(baseMonth));
            var latestAllowed = MonthStart(effective.AddMonths(-1));
            var newIndex = (await indices.ListAsync(i => i.IndexType == type && i.ReferenceMonth <= latestAllowed && i.ReferenceMonth > baseMonth, cancellationToken).ConfigureAwait(false))
                .OrderByDescending(i => i.ReferenceMonth)
                .FirstOrDefault()
                ?? throw SubscriptionBillingErrors.NewIndexMissing(type, Month(baseMonth), Month(latestAllowed));

            var (variation, applied, capped) = IndexationFigures.Percentages(baseIndex.IndexValue, newIndex.IndexValue, subscription.IndexationRatioPercent, subscription.IndexationCapPercent);
            var multiplier = 1m + SubscriptionMoney.Divide(applied, 100m);
            var lines = new List<IndexationLineDto>();
            foreach (var item in context.Items.Where(i => !string.Equals(i.ItemType, SubscriptionItemTypes.UsageMeter, StringComparison.Ordinal)))
            {
                var oldFactor = item.PriceFactor;
                var newFactor = SubscriptionMoney.Round((oldFactor == 0m ? 1m : oldFactor) * multiplier, 8);
                lines.Add(new IndexationLineDto(
                    item.Id,
                    item.Description,
                    PricingCalculator.ItemAmount(item, context.Plan, context.Tiers),
                    PricingCalculator.ItemAmount(item, context.Plan, context.Tiers, priceFactor: newFactor),
                    oldFactor,
                    newFactor));
            }

            return new IndexationSheetDto(
                subscription.Id,
                subscription.SubscriptionNumber,
                type,
                baseMonth,
                newIndex.ReferenceMonth,
                baseIndex.IndexValue,
                newIndex.IndexValue,
                SubscriptionMoney.Round4(variation),
                SubscriptionMoney.Round2(subscription.IndexationRatioPercent),
                subscription.IndexationCapPercent,
                capped,
                applied,
                effective,
                SubscriptionMoney.Round2(lines.Sum(l => l.OldAmount)),
                SubscriptionMoney.Round2(lines.Sum(l => l.NewAmount)),
                SubscriptionMoney.Round2(subscription.Mrr),
                SubscriptionMoney.Round2(subscription.Mrr * multiplier),
                lines);
        }
    }

    /// <summary>Applies the adjustment of the cycle; applying it again for the same day and index returns the first one.</summary>
    /// <param name="context">The subscription.</param>
    /// <param name="effectiveDate">The day the adjustment takes effect, or <see langword="null"/> for the next indexation day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The adjustment, tracked for insertion when it is new.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The subscription has no clause, or an index is missing.</exception>
    public Task<IndexationAdjustment> ApplyAsync(SubscriptionContext context, DateOnly? effectiveDate, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return RunAsync();

        async Task<IndexationAdjustment> RunAsync()
        {
            var subscription = context.Subscription;
            var type = subscription.IndexationType ?? throw SubscriptionBillingErrors.NoIndexationClause();
            var effective = effectiveDate ?? subscription.NextIndexationDate ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            var existing = (await adjustments.ListAsync(a => a.SubscriptionId == subscription.Id && a.EffectiveDate == effective && a.IndexType == type, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
            if (existing is not null)
            {
                return existing;
            }

            var sheet = await PreviewAsync(context, effective, cancellationToken).ConfigureAwait(false);
            var mrrBefore = SubscriptionMoney.Round2(subscription.Mrr);
            foreach (var line in sheet.Items)
            {
                var item = context.Items.First(i => i.Id == line.ItemId);
                item.SetPriceFactor(line.NewPriceFactor);
                item.SetSubtotal(line.NewAmount);
            }

            subscription.RecordIndexation(sheet.ReferenceMonth, effective.AddYears(1), await calendar.NowAsync(cancellationToken).ConfigureAwait(false));
            var counted = string.Equals(subscription.Status, SubscriptionStatuses.Active, StringComparison.Ordinal) || string.Equals(subscription.Status, SubscriptionStatuses.PastDue, StringComparison.Ordinal);
            var (_, mrrAfter) = context.RefreshMrr(counted);
            var adjustment = new IndexationAdjustment(subscription.Id, type, sheet.BaseMonth, sheet.ReferenceMonth, effective, JsonSerializer.Serialize(sheet, SheetOptions));
            adjustment.Record(new IndexationFigures(sheet.BaseIndex, sheet.NewIndex, sheet.VariationPct, sheet.AppliedPct, sheet.OldRecurringAmount, sheet.NewRecurringAmount), mrrBefore, mrrAfter);
            await adjustments.AddAsync(adjustment, cancellationToken).ConfigureAwait(false);
            var reason = string.Create(CultureInfo.InvariantCulture, $"Indexation {type.ToUpperInvariant()} {sheet.AppliedPct}%");
            var extra = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["indexation_adjustment_id"] = adjustment.Id.ToString("D", CultureInfo.InvariantCulture),
                ["indexation_applied_pct"] = sheet.AppliedPct.ToString(CultureInfo.InvariantCulture),
            };
            await book.AppendVersionAsync(subscription, new VersionEntry(effective, SubscriptionChangeTypes.Indexation, mrrBefore, mrrAfter, reason) { Extra = extra }, cancellationToken).ConfigureAwait(false);
            return adjustment;
        }
    }

    private static DateOnly MonthStart(DateOnly date) => new(date.Year, date.Month, 1);

    private static string Month(DateOnly date) => date.ToString("yyyy-MM", CultureInfo.InvariantCulture);
}
