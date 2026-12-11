// <copyright file="Subscription.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// A subscription contract of a customer (table "sub_subscriptions", Laravel "Subscription"): a plan with its lines, the billing
/// periods, the trial, the committed term, the renewal and indexation terms, and the monthly and annual recurring revenue.
/// </summary>
public sealed class Subscription : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 255;

    /// <summary>The longest note.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>The longest subscription number.</summary>
    public const int NumberMaxLength = 50;

    /// <summary>
    /// Initializes a new instance of the <see cref="Subscription"/> class.
    /// </summary>
    /// <param name="subscriptionNumber">The number from the "subscription" series.</param>
    /// <param name="customerId">The customer.</param>
    /// <param name="plan">The plan.</param>
    /// <param name="status">The first status: trialing or active.</param>
    /// <param name="opening">The dates and terms.</param>
    public Subscription(string subscriptionNumber, Guid customerId, SubscriptionPlan plan, string status, SubscriptionOpening opening)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(opening);
        SubscriptionNumber = CatalogText.Required(subscriptionNumber, NumberMaxLength, nameof(subscriptionNumber));
        CustomerId = customerId;
        PlanId = plan.Id;
        Status = status;
        Name = CatalogText.Optional(opening.Name, NameMaxLength, nameof(opening)) ?? plan.Name;
        StartDate = opening.StartDate;
        BillingAnchorDate = opening.BillingAnchorDate;
        BillingAlignment = opening.BillingAlignment;
        CurrentPeriodStart = opening.CurrentPeriodStart;
        CurrentPeriodEnd = opening.CurrentPeriodEnd;
        TrialEndDate = opening.TrialEndDate;
        TermEndDate = opening.TermEndDate;
        RenewalType = opening.AutoRenew ? "evergreen" : "manual";
        ContractTermMonths = opening.ContractTermMonths;
        AutoRenew = opening.AutoRenew;
        CancellationNoticeDays = opening.CancellationNoticeDays;
        RenewalNoticeDays = opening.RenewalNoticeDays;
        RenewalPriceIncreasePercent = opening.RenewalPriceIncreasePercent is { } increase ? SubscriptionMoney.Round4(increase) : null;
        IndexationType = opening.IndexationType;
        IndexationRatioPercent = SubscriptionMoney.Round2(opening.IndexationRatioPercent);
        IndexationCapPercent = opening.IndexationCapPercent is { } cap ? SubscriptionMoney.Round(cap, 3) : null;
        IndexationBaseMonth = opening.IndexationBaseMonth;
        NextIndexationDate = opening.NextIndexationDate;
        BillingDayOfMonth = opening.BillingDayOfMonth;
        PaymentTermsDays = opening.PaymentTermsDays;
        PaymentMethod = opening.PaymentMethod;
        BankAccountId = opening.BankAccountId;
        Currency = opening.Currency;
        Notes = CatalogText.Optional(opening.Notes, NotesMaxLength, nameof(opening));
        Metadata = opening.Metadata;
    }

    /// <summary>Initializes a new instance of the <see cref="Subscription"/> class for the persistence layer.</summary>
    private Subscription()
    {
        SubscriptionNumber = string.Empty;
        Status = SubscriptionStatuses.Draft;
        BillingAlignment = BillingAlignments.Anniversary;
        RenewalType = "evergreen";
        PaymentMethod = SubscriptionPaymentMethods.SepaDirectDebit;
        Currency = "EUR";
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the number.</summary>
    public string SubscriptionNumber { get; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; }

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; }

    /// <summary>Gets the plan.</summary>
    public Guid PlanId { get; }

    /// <summary>Gets the status, see <see cref="SubscriptionStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the first day.</summary>
    public DateOnly StartDate { get; }

    /// <summary>Gets the first billing day.</summary>
    public DateOnly? BillingAnchorDate { get; }

    /// <summary>Gets how the periods are aligned.</summary>
    public string BillingAlignment { get; }

    /// <summary>Gets the first day of the current period.</summary>
    public DateOnly CurrentPeriodStart { get; }

    /// <summary>Gets the last day of the current period.</summary>
    public DateOnly CurrentPeriodEnd { get; }

    /// <summary>Gets the last day of the trial.</summary>
    public DateOnly? TrialEndDate { get; }

    /// <summary>Gets the last day of the committed term.</summary>
    public DateOnly? TermEndDate { get; }

    /// <summary>Gets the renewal type: evergreen or manual.</summary>
    public string RenewalType { get; }

    /// <summary>Gets the months of the committed term.</summary>
    public int ContractTermMonths { get; }

    /// <summary>Gets a value indicating whether the subscription renews itself.</summary>
    public bool AutoRenew { get; }

    /// <summary>Gets the days of notice to cancel.</summary>
    public int CancellationNoticeDays { get; }

    /// <summary>Gets the days of notice before a renewal.</summary>
    public int RenewalNoticeDays { get; }

    /// <summary>Gets the price increase of a renewal, in percent.</summary>
    public decimal? RenewalPriceIncreasePercent { get; }

    /// <summary>Gets a value indicating whether the subscription ends with the period.</summary>
    public bool CancelAtPeriodEnd { get; }

    /// <summary>Gets the kind of cancellation.</summary>
    public string? CancellationType { get; }

    /// <summary>Gets the code of the reason of the cancellation.</summary>
    public string? CancellationReasonCode { get; }

    /// <summary>Gets the reason of the cancellation.</summary>
    public string? CancellationReason { get; }

    /// <summary>Gets the day the cancellation takes effect.</summary>
    public DateOnly? CancellationEffectiveDate { get; }

    /// <summary>Gets when the subscription was paused.</summary>
    public DateTime? PausedAt { get; }

    /// <summary>Gets the day a pause ends.</summary>
    public DateOnly? ResumeOn { get; }

    /// <summary>Gets the index the price follows.</summary>
    public string? IndexationType { get; }

    /// <summary>Gets the share of the index change applied, in percent.</summary>
    public decimal IndexationRatioPercent { get; }

    /// <summary>Gets the cap of one adjustment, in percent.</summary>
    public decimal? IndexationCapPercent { get; }

    /// <summary>Gets the first day of the month the index is measured from.</summary>
    public DateOnly? IndexationBaseMonth { get; }

    /// <summary>Gets the day of the next adjustment.</summary>
    public DateOnly? NextIndexationDate { get; }

    /// <summary>Gets the day of the month invoices are issued.</summary>
    public int BillingDayOfMonth { get; }

    /// <summary>Gets the days of credit of the invoices.</summary>
    public int PaymentTermsDays { get; }

    /// <summary>Gets the payment method.</summary>
    public string PaymentMethod { get; }

    /// <summary>Gets the bank account of the collection.</summary>
    public Guid? BankAccountId { get; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; }

    /// <summary>Gets the monthly recurring revenue.</summary>
    public decimal Mrr { get; private set; }

    /// <summary>Gets the annual recurring revenue.</summary>
    public decimal Arr { get; private set; }

    /// <summary>Gets a value indicating whether an approval workflow holds the subscription.</summary>
    public bool IsLocked { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; }

    /// <summary>Gets the free metadata, as JSON.</summary>
    public string? Metadata { get; }

    /// <summary>Gets a value indicating whether the subscription is cancelled or expired.</summary>
    public bool IsCancelled => SubscriptionStatuses.Closed.Contains(Status, StringComparer.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Stores the recurring revenue.</summary>
    /// <param name="mrr">The monthly recurring revenue.</param>
    public void SetRecurringRevenue(decimal mrr)
    {
        Mrr = SubscriptionMoney.Round2(mrr);
        Arr = SubscriptionMoney.Round2(Mrr * 12m);
    }

    /// <summary>Activates a subscription that waited for an approval.</summary>
    /// <param name="status">The new status: trialing while the trial runs, active otherwise.</param>
    public void Activate(string status)
    {
        Status = status;
        IsLocked = false;
    }
}
