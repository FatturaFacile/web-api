// <copyright file="SubscriptionReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// Presents subscriptions with their plan, customer name and, for a detail, their lines and versions.
/// </summary>
/// <param name="plans">The plans.</param>
/// <param name="customers">The contacts.</param>
/// <param name="items">The subscription lines.</param>
/// <param name="versions">The subscription versions.</param>
/// <param name="planReader">The plan presenter.</param>
public sealed class SubscriptionReader(
    IRepository<SubscriptionPlan> plans,
    IRepository<Contact> customers,
    IRepository<SubscriptionItem> items,
    IRepository<SubscriptionVersion> versions,
    PlanReader planReader)
{
    /// <summary>Presents subscriptions.</summary>
    /// <param name="subscriptions">The subscriptions.</param>
    /// <param name="detailed">Whether to load the tiers and features of the plan, the lines and the versions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The subscriptions as the API shows them, in the same order.</returns>
    public Task<IReadOnlyList<SubscriptionDto>> PresentAsync(IReadOnlyList<Subscription> subscriptions, bool detailed, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(subscriptions);
        return PresentCoreAsync(subscriptions, detailed, cancellationToken);
    }

    private static SubscriptionItemDto PresentItem(SubscriptionItem item) =>
        new(item.Id, item.ItemType, item.Description, item.Quantity, item.UnitPrice, item.DiscountPercentage, item.TaxRate, item.PriceFactor, item.SubtotalRecurring, item.MetricId);

    private static SubscriptionVersionDto PresentVersion(SubscriptionVersion version) =>
        new(version.VersionNumber, version.ChangeType, version.EffectiveDate, version.MrrBefore, version.MrrAfter, version.ProrationAmount, version.ChangeReason);

    private static SubscriptionDto Present(Subscription s, PlanDto? plan, string? customerName, IReadOnlyList<SubscriptionItemDto> lines, IReadOnlyList<SubscriptionVersionDto> history) =>
        new(
            s.Id,
            s.TenantId,
            s.SubscriptionNumber,
            s.Name,
            s.CustomerId,
            s.PlanId,
            plan,
            plan?.Name,
            customerName,
            s.Status,
            s.StartDate,
            s.TrialEndDate,
            s.BillingAlignment,
            s.CurrentPeriodStart,
            s.CurrentPeriodEnd,
            s.IsCancelled ? null : s.CurrentPeriodStart,
            s.TermEndDate,
            s.ContractTermMonths,
            s.AutoRenew,
            s.RenewalNoticeDays,
            s.CancellationNoticeDays,
            s.RenewalPriceIncreasePercent,
            s.CancelAtPeriodEnd,
            s.IndexationType,
            s.IndexationType is null ? null : s.IndexationRatioPercent,
            s.IndexationCapPercent,
            s.NextIndexationDate,
            s.CancellationType,
            s.CancellationReasonCode,
            s.CancellationReason,
            s.CancellationEffectiveDate,
            s.PausedAt,
            s.ResumeOn,
            s.PaymentTermsDays,
            s.PaymentMethod,
            s.Currency,
            s.Mrr,
            s.Arr,
            s.IsLocked,
            lines,
            history,
            s.CreatedAt,
            s.UpdatedAt);

    private async Task<IReadOnlyList<SubscriptionDto>> PresentCoreAsync(IReadOnlyList<Subscription> subscriptions, bool detailed, CancellationToken cancellationToken)
    {
        if (subscriptions.Count == 0)
        {
            return [];
        }

        var ids = subscriptions.Select(s => s.Id).ToArray();
        var planIds = subscriptions.Select(s => s.PlanId).Distinct().ToArray();
        var customerIds = subscriptions.Select(s => s.CustomerId).Distinct().ToArray();
        var planRows = await plans.ListAsync(p => planIds.Contains(p.Id), cancellationToken).ConfigureAwait(false);
        var planDtos = detailed
            ? await planReader.PresentAsync(planRows, cancellationToken).ConfigureAwait(false)
            : [.. planRows.Select(PlanReader.Present)];
        var names = (await customers.ListAsync(c => customerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.DisplayName);
        var lines = detailed ? await items.ListAsync(i => ids.Contains(i.SubscriptionId), cancellationToken).ConfigureAwait(false) : [];
        var history = detailed ? await versions.ListAsync(v => ids.Contains(v.SubscriptionId), cancellationToken).ConfigureAwait(false) : [];
        return
        [
            .. subscriptions.Select(s =>
            {
                var plan = planDtos.FirstOrDefault(p => p.Id == s.PlanId);
                var customer = names.GetValueOrDefault(s.CustomerId);
                return Present(
                    s,
                    plan,
                    string.IsNullOrWhiteSpace(customer) ? null : customer,
                    [.. lines.Where(i => i.SubscriptionId == s.Id).OrderBy(i => i.CreatedAt).ThenBy(i => i.Id).Select(PresentItem)],
                    [.. history.Where(v => v.SubscriptionId == s.Id).OrderBy(v => v.VersionNumber).Select(PresentVersion)]);
            }),
        ];
    }
}
