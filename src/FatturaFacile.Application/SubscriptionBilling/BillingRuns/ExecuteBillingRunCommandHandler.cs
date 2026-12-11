// <copyright file="ExecuteBillingRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.BillingRuns;

/// <summary>
/// Handles <see cref="ExecuteBillingRunCommand"/> (Laravel "RecurringBillingService::executeBillingRun"): every subscription with a period
/// due (or a pause that ends) up to the horizon is billed by the recurring billing, which stops at its first failure; the run counts the
/// periods invoiced, the subscriptions that failed and the gross amount invoiced.
/// </summary>
/// <param name="runs">The billing runs.</param>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="loader">The subscription loader.</param>
/// <param name="biller">The recurring billing.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExecuteBillingRunCommandHandler(
    IRepository<SubscriptionBillingRun> runs,
    IRepository<Subscription> subscriptions,
    SubscriptionLoader loader,
    SubscriptionBiller biller,
    ITenantCalendar calendar,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<ExecuteBillingRunCommand, BillingRunDto>
{
    private const int SuffixLength = 8;

    /// <inheritdoc/>
    public Task<BillingRunDto> Handle(ExecuteBillingRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BillingRunDto> HandleCoreAsync(ExecuteBillingRunCommand command, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var runDate = command.RunDate.Value ?? today;
        var horizon = runDate.AddDays(Math.Max(0, command.LookaheadDays.Value ?? 0));
        var suffix = Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture)[..SuffixLength].ToUpperInvariant();
        var run = new SubscriptionBillingRun($"RUN-{runDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}-{suffix}", runDate, horizon, today, currentUser.UserId);
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var only = command.SubscriptionId.Value;
        string[] billable = [.. SubscriptionStatuses.Billable];
        const string Paused = SubscriptionStatuses.Paused;
        var current = await subscriptions.ListAsync(
            s => (only == null || s.Id == only) && billable.Contains(s.Status) && s.CurrentPeriodStart <= horizon,
            cancellationToken).ConfigureAwait(false);
        var resuming = await subscriptions.ListAsync(
            s => s.Status == Paused && s.ResumeOn <= horizon,
            cancellationToken).ConfigureAwait(false);
        var due = current.Concat(resuming.Where(s => only == null || s.Id == only)).DistinctBy(s => s.Id).OrderBy(s => s.Id).ToList();

        var invoiced = 0;
        var failed = 0;
        var total = 0m;
        var errors = new JsonArray();
        foreach (var subscription in due)
        {
            var context = await loader.LoadAsync(subscription.Id, cancellationToken).ConfigureAwait(false);
            var outcome = await biller.BillAsync(context, horizon, runDate, run.Id, cancellationToken).ConfigureAwait(false);
            invoiced += outcome.Schedules.Count;
            total += outcome.Schedules.Sum(s => s.EstimatedAmount);
            if (outcome.Error is { } error)
            {
                failed++;
                errors.Add(new JsonObject { ["subscription_id"] = subscription.Id.ToString("D", CultureInfo.InvariantCulture), ["error"] = error });
            }
        }

        run.Complete(due.Count, invoiced, failed, total, errors.Count > 0 ? errors.ToJsonString() : null);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return BillingRunDto.From(run);
    }
}
