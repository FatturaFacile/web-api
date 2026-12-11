// <copyright file="CreateSubscriptionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Creates a subscription of a customer to a plan: in trial when the plan (or the request) gives trial days, active otherwise.
/// </summary>
public sealed record CreateSubscriptionCommand : ICommand<SubscriptionDto>, ITransactionalRequest
{
    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the plan, which must be available.</summary>
    public Optional<Guid?> PlanId { get; init; }

    /// <summary>Gets the name; the plan name when absent.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>Gets the quantity of the plan line (seats); 1 when absent.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the days of trial; the trial of the plan when absent.</summary>
    public Optional<int?> TrialDays { get; init; }

    /// <summary>Gets how the periods are aligned; the alignment of the plan when absent.</summary>
    public Optional<string?> BillingAlignment { get; init; }

    /// <summary>Gets the months of the committed term; 12 when absent.</summary>
    public Optional<int?> ContractTermMonths { get; init; }

    /// <summary>Gets whether the subscription renews itself; true when absent.</summary>
    public Optional<bool?> AutoRenew { get; init; }

    /// <summary>Gets the days of notice before a renewal; 30 when absent.</summary>
    public Optional<int?> RenewalNoticeDays { get; init; }

    /// <summary>Gets the days of notice to cancel; 30 when absent.</summary>
    public Optional<int?> CancellationNoticeDays { get; init; }

    /// <summary>Gets the price increase of a renewal, in percent.</summary>
    public Optional<decimal?> RenewalPriceIncreasePercent { get; init; }

    /// <summary>Gets the day of the month invoices are issued; the day of the start date when absent.</summary>
    public Optional<int?> BillingDayOfMonth { get; init; }

    /// <summary>Gets the days of credit of the invoices; 30 when absent.</summary>
    public Optional<int?> PaymentTermsDays { get; init; }

    /// <summary>Gets the payment method; a SEPA direct debit when absent.</summary>
    public Optional<string?> PaymentMethod { get; init; }

    /// <summary>Gets the index the price follows.</summary>
    public Optional<string?> IndexationType { get; init; }

    /// <summary>Gets the share of the index change applied, in percent; 100 when absent.</summary>
    public Optional<decimal?> IndexationRatioPct { get; init; }

    /// <summary>Gets the cap of one adjustment, in percent.</summary>
    public Optional<decimal?> IndexationCapPct { get; init; }

    /// <summary>Gets the month the index is measured from, as "yyyy-MM"; the month of the start date when absent.</summary>
    public Optional<string?> IndexationBaseMonth { get; init; }

    /// <summary>Gets the bank account of the collection.</summary>
    public Optional<Guid?> BankAccountId { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the lines added next to the plan line.</summary>
    public Optional<IReadOnlyList<SubscriptionItemInput>?> Items { get; init; }

    /// <summary>Gets the free metadata, as JSON.</summary>
    public Optional<string?> Metadata { get; init; }
}
