// <copyright file="CreateSubscriptionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Handles <see cref="CreateSubscriptionCommand"/> (Laravel "SubscriptionLifecycleService::createSubscription"): numbers the
/// subscription, works out the trial, the first billing period and the term, writes the plan line and the added lines, computes the
/// recurring revenue and records the first version.
/// </summary>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="plans">The plans.</param>
/// <param name="items">The subscription lines.</param>
/// <param name="planReader">The plan presenter.</param>
/// <param name="book">The books of the subscriptions.</param>
/// <param name="reader">The subscription presenter.</param>
/// <param name="sequence">The gapless document numbers.</param>
/// <param name="events">The document timeline.</param>
/// <param name="tenants">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateSubscriptionCommandHandler(
    IRepository<Subscription> subscriptions,
    IRepository<SubscriptionPlan> plans,
    IRepository<SubscriptionItem> items,
    PlanReader planReader,
    SubscriptionBook book,
    SubscriptionReader reader,
    IDocumentSequence sequence,
    IDocumentEventRecorder events,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateSubscriptionCommand, SubscriptionDto>
{
    /// <inheritdoc/>
    public Task<SubscriptionDto> Handle(CreateSubscriptionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static SubscriptionOpening Opening(CreateSubscriptionCommand command, SubscriptionPlan plan)
    {
        var start = command.StartDate.Value!.Value;
        var trialDays = Math.Max(0, command.TrialDays.Value ?? plan.TrialPeriodDays);
        DateOnly? trialEnd = trialDays > 0 ? start.AddDays(trialDays - 1) : null;
        var firstBilling = trialEnd?.AddDays(1) ?? start;
        var alignment = command.BillingAlignment.Value ?? plan.BillingAlignment;
        var (periodStart, periodEnd) = BillingCalendar.Period(firstBilling, firstBilling, plan.BillingInterval, plan.IntervalCount, alignment);
        var termMonths = Math.Max(1, command.ContractTermMonths.Value ?? 12);
        var indexed = command.IndexationType.Value;
        var baseMonth = indexed is null
            ? (DateOnly?)null
            : MonthStart(command.IndexationBaseMonth.Value, start);
        return new SubscriptionOpening
        {
            Name = command.Name.Value,
            StartDate = start,
            BillingAnchorDate = firstBilling,
            BillingAlignment = alignment,
            CurrentPeriodStart = periodStart,
            CurrentPeriodEnd = periodEnd,
            TrialEndDate = trialEnd,
            TermEndDate = start.AddMonths(termMonths).AddDays(-1),
            ContractTermMonths = termMonths,
            AutoRenew = command.AutoRenew.Value ?? true,
            CancellationNoticeDays = command.CancellationNoticeDays.Value ?? 30,
            RenewalNoticeDays = command.RenewalNoticeDays.Value ?? 30,
            RenewalPriceIncreasePercent = command.RenewalPriceIncreasePercent.Value,
            IndexationType = indexed,
            IndexationRatioPercent = indexed is null ? 100m : command.IndexationRatioPct.Value ?? 100m,
            IndexationCapPercent = indexed is null ? null : command.IndexationCapPct.Value,
            IndexationBaseMonth = baseMonth,
            NextIndexationDate = indexed is null ? null : start.AddYears(1),
            BillingDayOfMonth = command.BillingDayOfMonth.Value ?? start.Day,
            PaymentTermsDays = command.PaymentTermsDays.Value ?? 30,
            PaymentMethod = command.PaymentMethod.Value ?? SubscriptionPaymentMethods.SepaDirectDebit,
            BankAccountId = command.BankAccountId.Value,
            Currency = plan.Currency,
            Notes = command.Notes.Value,
            Metadata = command.Metadata.Value,
        };
    }

    private static DateOnly MonthStart(string? month, DateOnly fallback) =>
        month is null
            ? new DateOnly(fallback.Year, fallback.Month, 1)
            : DateOnly.ParseExact(month + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private async Task<SubscriptionDto> HandleCoreAsync(CreateSubscriptionCommand command, CancellationToken cancellationToken)
    {
        var plan = (await plans.GetByIdAsync(command.PlanId.Value!.Value, cancellationToken).ConfigureAwait(false))!;
        var tiers = await planReader.TiersOfAsync(plan.Id, cancellationToken).ConfigureAwait(false);
        var opening = Opening(command, plan);
        var number = (await sequence.NextAsync(DocumentTypes.Subscription, opening.StartDate.Year, cancellationToken).ConfigureAwait(false)).Number;
        var status = opening.TrialEndDate is null ? SubscriptionStatuses.Active : SubscriptionStatuses.Trialing;
        var subscription = new Subscription(number, command.CustomerId.Value!.Value, plan, status, opening);
        subscription.AssignTenant(tenants.TenantId);
        await subscriptions.AddAsync(subscription, cancellationToken).ConfigureAwait(false);

        var lines = new List<SubscriptionItem>();
        var planLine = new SubscriptionItem(subscription.Id, SubscriptionItemTypes.Plan, plan.Name, command.Quantity.Value ?? 1m, plan.BasePrice);
        planLine.LinkPlan(plan.Id);
        lines.Add(planLine);
        foreach (var input in command.Items.Value ?? [])
        {
            var line = new SubscriptionItem(
                subscription.Id,
                input.ItemType.Value ?? SubscriptionItemTypes.Addon,
                input.Description.Value!,
                input.Quantity.Value ?? 1m,
                input.UnitPrice.Value ?? 0m);
            line.Adjust(input.DiscountPercentage.Value ?? 0m, input.TaxRate.Value, metricId: null);
            lines.Add(line);
        }

        foreach (var line in lines)
        {
            line.SetSubtotal(PricingCalculator.ItemAmount(line, plan, tiers));
            line.AssignTenant(tenants.TenantId);
            await items.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        var (_, mrr) = SubscriptionBook.RefreshMrr(subscription, lines, plan, tiers, counted: !string.Equals(status, SubscriptionStatuses.Trialing, StringComparison.Ordinal));
        await book.AppendVersionAsync(subscription, opening.StartDate, SubscriptionChangeTypes.Initial, 0m, mrr, "Subscription created", cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(DocumentTypes.Subscription, subscription.Id, "created", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([subscription], detailed: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
