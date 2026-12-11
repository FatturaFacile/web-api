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
    public Guid PlanId { get; private set; }

    /// <summary>Gets the status, see <see cref="SubscriptionStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the first day.</summary>
    public DateOnly StartDate { get; }

    /// <summary>Gets the first billing day.</summary>
    public DateOnly? BillingAnchorDate { get; }

    /// <summary>Gets how the periods are aligned.</summary>
    public string BillingAlignment { get; }

    /// <summary>Gets the first day of the current period.</summary>
    public DateOnly CurrentPeriodStart { get; private set; }

    /// <summary>Gets the last day of the current period.</summary>
    public DateOnly CurrentPeriodEnd { get; private set; }

    /// <summary>Gets the last day of the trial.</summary>
    public DateOnly? TrialEndDate { get; }

    /// <summary>Gets the last day of the committed term.</summary>
    public DateOnly? TermEndDate { get; private set; }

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
    public bool CancelAtPeriodEnd { get; private set; }

    /// <summary>Gets the kind of cancellation.</summary>
    public string? CancellationType { get; private set; }

    /// <summary>Gets the code of the reason of the cancellation.</summary>
    public string? CancellationReasonCode { get; private set; }

    /// <summary>Gets the reason of the cancellation.</summary>
    public string? CancellationReason { get; private set; }

    /// <summary>Gets the day the cancellation takes effect.</summary>
    public DateOnly? CancellationEffectiveDate { get; private set; }

    /// <summary>Gets when the subscription was paused.</summary>
    public DateTime? PausedAt { get; private set; }

    /// <summary>Gets why the subscription was paused.</summary>
    public string? PauseReason { get; private set; }

    /// <summary>Gets when the subscription was cancelled.</summary>
    public DateTime? CancelledAt { get; private set; }

    /// <summary>Gets when the subscription was last billed.</summary>
    public DateTime? LastBilledAt { get; private set; }

    /// <summary>Gets when the subscription was last indexed.</summary>
    public DateTime? LastIndexedAt { get; private set; }

    /// <summary>Gets the day a pause ends.</summary>
    public DateOnly? ResumeOn { get; private set; }

    /// <summary>Gets the index the price follows.</summary>
    public string? IndexationType { get; private set; }

    /// <summary>Gets the share of the index change applied, in percent.</summary>
    public decimal IndexationRatioPercent { get; private set; }

    /// <summary>Gets the cap of one adjustment, in percent.</summary>
    public decimal? IndexationCapPercent { get; private set; }

    /// <summary>Gets the first day of the month the index is measured from.</summary>
    public DateOnly? IndexationBaseMonth { get; private set; }

    /// <summary>Gets the day of the next adjustment.</summary>
    public DateOnly? NextIndexationDate { get; private set; }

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

    /// <summary>Gets the first day the periods are counted from: the first billing day, otherwise the start.</summary>
    public DateOnly Anchor => BillingAnchorDate ?? StartDate;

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

    /// <summary>Sets the status.</summary>
    /// <param name="status">The status, see <see cref="SubscriptionStatuses"/>.</param>
    public void SetStatus(string status) => Status = status;

    /// <summary>Pauses the subscription, optionally until a day.</summary>
    /// <param name="now">The moment of the pause.</param>
    /// <param name="reason">Why, cut to 255 characters.</param>
    /// <param name="resumeOn">The day the pause ends, or <see langword="null"/> until it is reactivated.</param>
    public void Pause(DateTime now, string reason, DateOnly? resumeOn)
    {
        ArgumentNullException.ThrowIfNull(reason);
        Status = SubscriptionStatuses.Paused;
        PausedAt = now;
        PauseReason = reason.Length > 255 ? reason[..255] : reason;
        ResumeOn = resumeOn;
    }

    /// <summary>Resumes a paused subscription: it is active again and no longer paused.</summary>
    public void Resume()
    {
        Status = SubscriptionStatuses.Active;
        PausedAt = null;
        PauseReason = null;
        ResumeOn = null;
    }

    /// <summary>Moves the current period.</summary>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    public void MovePeriod(DateOnly start, DateOnly end)
    {
        CurrentPeriodStart = start;
        CurrentPeriodEnd = end;
    }

    /// <summary>Moves the end of the committed term.</summary>
    /// <param name="termEnd">The last day of the term.</param>
    public void ExtendTerm(DateOnly termEnd) => TermEndDate = termEnd;

    /// <summary>Moves the subscription to another plan.</summary>
    /// <param name="planId">The plan.</param>
    public void ChangePlan(Guid planId) => PlanId = planId;

    /// <summary>Records why and how the subscription is cancelled.</summary>
    /// <param name="reason">The reason, cut to 150 characters.</param>
    /// <param name="reasonCode">The code of the reason.</param>
    /// <param name="type">The kind of cancellation.</param>
    /// <param name="atPeriodEnd">Whether it takes effect at the end of the term.</param>
    /// <param name="effectiveDate">The day it takes effect.</param>
    /// <param name="cancelledAt">The moment of an immediate cancellation, or <see langword="null"/>.</param>
    public void Cancel(string reason, string reasonCode, string type, bool atPeriodEnd, DateOnly effectiveDate, DateTime? cancelledAt)
    {
        ArgumentNullException.ThrowIfNull(reason);
        CancellationReason = reason.Length > 150 ? reason[..150] : reason;
        CancellationReasonCode = reasonCode;
        CancellationType = type;
        CancelAtPeriodEnd = atPeriodEnd;
        CancellationEffectiveDate = effectiveDate;
        CancelledAt = cancelledAt ?? CancelledAt;
    }

    /// <summary>Closes the subscription: cancelled or expired.</summary>
    /// <param name="status">The closing status.</param>
    /// <param name="effectiveDate">The day it ended.</param>
    /// <param name="now">The moment.</param>
    public void Close(string status, DateOnly effectiveDate, DateTime now)
    {
        Status = status;
        if (string.Equals(status, SubscriptionStatuses.Cancelled, StringComparison.Ordinal))
        {
            CancelledAt ??= now;
        }

        CancellationEffectiveDate = effectiveDate;
    }

    /// <summary>Records that the subscription was billed.</summary>
    /// <param name="now">The moment.</param>
    public void RecordBilling(DateTime now) => LastBilledAt = now;

    /// <summary>Sets, changes or removes (a <see langword="null"/> type) the indexation clause.</summary>
    /// <param name="type">The index, or <see langword="null"/> to remove the clause.</param>
    /// <param name="ratioPercent">The share of the index change applied, in percent.</param>
    /// <param name="capPercent">The cap of one adjustment, in percent.</param>
    /// <param name="baseMonth">The first day of the base month.</param>
    /// <param name="nextDate">The day of the next adjustment.</param>
    public void ConfigureIndexation(string? type, decimal ratioPercent, decimal? capPercent, DateOnly? baseMonth, DateOnly? nextDate)
    {
        IndexationType = type;
        IndexationRatioPercent = type is null ? 100m : SubscriptionMoney.Round2(ratioPercent);
        IndexationCapPercent = type is null || capPercent is null ? null : SubscriptionMoney.Round(capPercent.Value, 3);
        IndexationBaseMonth = type is null ? null : baseMonth;
        NextIndexationDate = type is null ? null : nextDate;
    }

    /// <summary>Records an applied indexation: the next base month and adjustment day.</summary>
    /// <param name="baseMonth">The month of the index applied, the base of the next one.</param>
    /// <param name="nextDate">The day of the next adjustment.</param>
    /// <param name="now">The moment.</param>
    public void RecordIndexation(DateOnly baseMonth, DateOnly nextDate, DateTime now)
    {
        IndexationBaseMonth = baseMonth;
        NextIndexationDate = nextDate;
        LastIndexedAt = now;
    }
}
