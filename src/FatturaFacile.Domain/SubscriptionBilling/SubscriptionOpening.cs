// <copyright file="SubscriptionOpening.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The values a subscription is opened with: its dates, term, renewal, indexation and payment settings.
/// </summary>
public sealed record SubscriptionOpening
{
    /// <summary>Gets the name; the plan name when empty.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the first day of the subscription.</summary>
    public DateOnly StartDate { get; init; }

    /// <summary>Gets the first billing day (the day after the trial when there is one).</summary>
    public DateOnly? BillingAnchorDate { get; init; }

    /// <summary>Gets how the periods are aligned.</summary>
    public string BillingAlignment { get; init; } = BillingAlignments.Anniversary;

    /// <summary>Gets the first day of the current period.</summary>
    public DateOnly CurrentPeriodStart { get; init; }

    /// <summary>Gets the last day of the current period.</summary>
    public DateOnly CurrentPeriodEnd { get; init; }

    /// <summary>Gets the last day of the trial.</summary>
    public DateOnly? TrialEndDate { get; init; }

    /// <summary>Gets the last day of the committed term.</summary>
    public DateOnly? TermEndDate { get; init; }

    /// <summary>Gets the months of the committed term.</summary>
    public int ContractTermMonths { get; init; } = 12;

    /// <summary>Gets a value indicating whether the subscription renews itself.</summary>
    public bool AutoRenew { get; init; } = true;

    /// <summary>Gets the days of notice to cancel.</summary>
    public int CancellationNoticeDays { get; init; } = 30;

    /// <summary>Gets the days of notice before a renewal.</summary>
    public int RenewalNoticeDays { get; init; } = 30;

    /// <summary>Gets the price increase of a renewal, in percent.</summary>
    public decimal? RenewalPriceIncreasePercent { get; init; }

    /// <summary>Gets the index the price follows.</summary>
    public string? IndexationType { get; init; }

    /// <summary>Gets the share of the index change applied, in percent.</summary>
    public decimal IndexationRatioPercent { get; init; } = 100m;

    /// <summary>Gets the cap of one adjustment, in percent.</summary>
    public decimal? IndexationCapPercent { get; init; }

    /// <summary>Gets the first day of the month the index is measured from.</summary>
    public DateOnly? IndexationBaseMonth { get; init; }

    /// <summary>Gets the day of the next adjustment.</summary>
    public DateOnly? NextIndexationDate { get; init; }

    /// <summary>Gets the day of the month invoices are issued.</summary>
    public int BillingDayOfMonth { get; init; } = 1;

    /// <summary>Gets the days of credit of the invoices.</summary>
    public int PaymentTermsDays { get; init; } = 30;

    /// <summary>Gets the payment method, see <see cref="SubscriptionPaymentMethods"/>.</summary>
    public string PaymentMethod { get; init; } = SubscriptionPaymentMethods.SepaDirectDebit;

    /// <summary>Gets the bank account of the collection.</summary>
    public Guid? BankAccountId { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = "EUR";

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the free metadata, as JSON.</summary>
    public string? Metadata { get; init; }
}
