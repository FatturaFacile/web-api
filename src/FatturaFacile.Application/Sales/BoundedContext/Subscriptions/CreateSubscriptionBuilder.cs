// <copyright file="CreateSubscriptionBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.Subscriptions;

/// <summary>
/// Builds a recurring subscription (Laravel "TransitionSubscriptionLifecycleHandler", creation branch): allocates the first period
/// pro rata and derives the monthly and annual recurring revenue from the billing cycle.
/// </summary>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class CreateSubscriptionBuilder(ITenantCalendar calendar) : ISbcRecordBuilder<CreateSubscriptionCommand, SbcRecurringSubscription>
{
    /// <summary>
    /// The monthly billing cycle.
    /// </summary>
    public const string Monthly = "monthly";

    /// <summary>
    /// The quarterly billing cycle.
    /// </summary>
    public const string Quarterly = "quarterly";

    /// <summary>
    /// The annual billing cycle.
    /// </summary>
    public const string Annual = "annual";

    /// <summary>
    /// The lifecycle status of a running subscription.
    /// </summary>
    public const string Active = "active";

    private const int DefaultDays = 30;
    private const int MonthsInYear = 12;
    private const int MonthsInQuarter = 3;

    /// <summary>
    /// Derives the monthly recurring revenue of an amount billed each cycle.
    /// </summary>
    /// <param name="amount">The amount of one cycle.</param>
    /// <param name="cycle">The billing cycle.</param>
    /// <returns>The monthly amount.</returns>
    public static decimal MonthlyRevenue(decimal amount, string cycle) => cycle switch
    {
        Annual => SbcMoney.Normalize(amount / MonthsInYear),
        Quarterly => SbcMoney.Normalize(amount / MonthsInQuarter),
        _ => amount,
    };

    /// <inheritdoc/>
    public Task<SbcRecurringSubscription> BuildAsync(CreateSubscriptionCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return BuildCoreAsync(command, cancellationToken);
    }

    private async Task<SbcRecurringSubscription> BuildCoreAsync(CreateSubscriptionCommand command, CancellationToken cancellationToken)
    {
        var baseAmount = SbcMoney.Normalize(command.BaseRecurringAmount.Value ?? 0m);
        var proRata = SbcMoney.AllocateProRata(baseAmount, command.ProRataActiveDays.Value ?? DefaultDays, command.ProRataPeriodDays.Value ?? DefaultDays);
        var cycle = command.BillingCycle.Value ?? Monthly;
        var mrr = SbcMoney.ToCents(MonthlyRevenue(SbcMoney.ToCents(baseAmount), cycle));
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return new SbcRecurringSubscription
        {
            DossierId = command.DossierId.Value,
            ContractCode = command.ContractCode.Value ?? SbcCodes.Next("SUB-", 6),
            PlanName = command.PlanName.Value ?? "Enterprise SaaS Plan",
            BillingCycle = cycle,
            Currency = (command.Currency.Value ?? "CHF").ToUpperInvariant(),
            BaseRecurringAmount = SbcMoney.ToCents(baseAmount),
            ProRataAdjustmentAmount = SbcMoney.ToCents(proRata),
            IndexationType = command.IndexationType.Value ?? "SWISS_LIK",
            LastIndexRatePct = 0m,
            RevaluedAmount = SbcMoney.ToCents(baseAmount),
            MrrAmount = mrr,
            ArrAmount = SbcMoney.ToCents(mrr * MonthsInYear),
            LifecycleStatus = Active,
            NextBillingDate = today.AddMonths(1),
        };
    }
}
