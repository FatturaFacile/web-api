// <copyright file="SupplierContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// A supplier contract or framework (blanket) agreement (table "supplier_contracts") with its ceiling (committed amount), the
/// guaranteed minimum spend, the amount consumed by call-off orders and its validity.
/// </summary>
public sealed class SupplierContract : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// The maximum length of the contract number.
    /// </summary>
    public const int NumberMaxLength = 100;

    /// <summary>
    /// The maximum length of the title.
    /// </summary>
    public const int TitleMaxLength = 255;

    /// <summary>
    /// The maximum length of the payment terms code.
    /// </summary>
    public const int PaymentTermsCodeMaxLength = 50;

    /// <summary>
    /// The length of an ISO 4217 currency code.
    /// </summary>
    public const int CurrencyLength = 3;

    /// <summary>
    /// The currency of a contract registered without one.
    /// </summary>
    public const string DefaultCurrency = "EUR";

    /// <summary>
    /// The percentage of the ceiling from which the balance warns, for a contract registered without one.
    /// </summary>
    public const decimal DefaultAlertThresholdPercent = 80m;

    /// <summary>
    /// The days before the end that raise a renewal alert, for a contract registered without one.
    /// </summary>
    public const int DefaultAlertDaysBefore = 30;

    /// <summary>
    /// The highest number of days of a notice period or of an alert window.
    /// </summary>
    public const int MaxTermDays = 3650;

    /// <summary>
    /// The highest renewal term in months.
    /// </summary>
    public const int MaxRenewalTermMonths = 600;

    /// <summary>
    /// Initializes a new instance of the <see cref="SupplierContract"/> class.
    /// </summary>
    /// <param name="supplierId">The supplier of the contract.</param>
    /// <param name="contractNumber">The contract number.</param>
    /// <param name="title">The title.</param>
    /// <param name="contractType">The contract type (see <see cref="SupplierContractTypes"/>).</param>
    /// <param name="startsAt">The first day of the contract.</param>
    /// <param name="endsAt">The last day of the contract (not before the first).</param>
    /// <exception cref="ArgumentOutOfRangeException">The type is unknown or the period is inverted.</exception>
    public SupplierContract(Guid supplierId, string contractNumber, string title, string contractType, DateOnly startsAt, DateOnly endsAt)
    {
        if (supplierId == Guid.Empty)
        {
            throw new ArgumentException("The supplier is required.", nameof(supplierId));
        }

        SupplierId = supplierId;
        ContractNumber = CatalogText.Required(contractNumber, NumberMaxLength, nameof(contractNumber));
        Title = CatalogText.Required(title, TitleMaxLength, nameof(title));
        ContractType = RequireType(contractType);
        EnsurePeriod(startsAt, endsAt);
        StartsAt = startsAt;
        EndsAt = endsAt;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the supplier of the contract (it never changes).
    /// </summary>
    public Guid SupplierId { get; }

    /// <summary>
    /// Gets the contract number.
    /// </summary>
    public string ContractNumber { get; private set; }

    /// <summary>
    /// Gets the title.
    /// </summary>
    public string Title { get; private set; }

    /// <summary>
    /// Gets the contract type (see <see cref="SupplierContractTypes"/>).
    /// </summary>
    public string ContractType { get; private set; }

    /// <summary>
    /// Gets the ceiling of the agreement (zero means no ceiling).
    /// </summary>
    public decimal TotalCommittedAmount { get; private set; }

    /// <summary>
    /// Gets the amount consumed by the call-off orders.
    /// </summary>
    public decimal ConsumedAmount { get; private set; }

    /// <summary>
    /// Gets the guaranteed minimum spend.
    /// </summary>
    public decimal? MinimumSpendAmount { get; private set; }

    /// <summary>
    /// Gets the percentage of the ceiling from which the balance warns.
    /// </summary>
    public decimal AlertThresholdPercent { get; private set; } = DefaultAlertThresholdPercent;

    /// <summary>
    /// Gets the currency of the amounts.
    /// </summary>
    public string Currency { get; private set; } = DefaultCurrency;

    /// <summary>
    /// Gets the first day of the contract.
    /// </summary>
    public DateOnly StartsAt { get; private set; }

    /// <summary>
    /// Gets the last day of the contract.
    /// </summary>
    public DateOnly EndsAt { get; private set; }

    /// <summary>
    /// Gets the payment terms code.
    /// </summary>
    public string? PaymentTermsCode { get; private set; }

    /// <summary>
    /// Gets the incoterm (see <see cref="Sales.Incoterms"/>).
    /// </summary>
    public string? Incoterms { get; private set; }

    /// <summary>
    /// Gets the status (see <see cref="SupplierContractStatuses"/>).
    /// </summary>
    public string Status { get; private set; } = SupplierContractStatuses.Draft;

    /// <summary>
    /// Gets a value indicating whether a workflow locked the contract against changes.
    /// </summary>
    public bool IsLocked { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the contract renews itself.
    /// </summary>
    public bool AutoRenew { get; private set; }

    /// <summary>
    /// Gets the notice period in days.
    /// </summary>
    public int? NoticePeriodDays { get; private set; }

    /// <summary>
    /// Gets the renewal term in months.
    /// </summary>
    public int? RenewalTermMonths { get; private set; }

    /// <summary>
    /// Gets the days before the end that raise a renewal alert.
    /// </summary>
    public int AlertDaysBefore { get; private set; } = DefaultAlertDaysBefore;

    /// <summary>
    /// Gets the last day to give notice: the end date minus the notice period.
    /// </summary>
    public DateOnly? NoticeDeadline { get; private set; }

    /// <summary>
    /// Gets the moment notice was given.
    /// </summary>
    public DateTime? NoticeGivenAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Sets the contract number.
    /// </summary>
    /// <param name="contractNumber">The number.</param>
    public void SetContractNumber(string contractNumber) =>
        ContractNumber = CatalogText.Required(contractNumber, NumberMaxLength, nameof(contractNumber));

    /// <summary>
    /// Sets the title.
    /// </summary>
    /// <param name="title">The title.</param>
    public void SetTitle(string title) => Title = CatalogText.Required(title, TitleMaxLength, nameof(title));

    /// <summary>
    /// Sets the contract type.
    /// </summary>
    /// <param name="contractType">The type (see <see cref="SupplierContractTypes"/>).</param>
    /// <exception cref="ArgumentOutOfRangeException">The type is unknown.</exception>
    public void SetContractType(string contractType) => ContractType = RequireType(contractType);

    /// <summary>
    /// Sets the validity of the contract.
    /// </summary>
    /// <param name="startsAt">The first day.</param>
    /// <param name="endsAt">The last day (not before the first).</param>
    /// <exception cref="ArgumentOutOfRangeException">The period is inverted.</exception>
    public void SetPeriod(DateOnly startsAt, DateOnly endsAt)
    {
        EnsurePeriod(startsAt, endsAt);
        StartsAt = startsAt;
        EndsAt = endsAt;
    }

    /// <summary>
    /// Sets the amounts of the contract.
    /// </summary>
    /// <param name="totalCommittedAmount">The ceiling (zero or more; zero means none).</param>
    /// <param name="consumedAmount">The consumed amount (zero or more).</param>
    /// <param name="minimumSpendAmount">The guaranteed minimum spend, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">An amount is negative.</exception>
    public void SetAmounts(decimal totalCommittedAmount, decimal consumedAmount, decimal? minimumSpendAmount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(totalCommittedAmount);
        ArgumentOutOfRangeException.ThrowIfNegative(consumedAmount);
        if (minimumSpendAmount is < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(minimumSpendAmount), minimumSpendAmount, "The minimum spend cannot be negative.");
        }

        TotalCommittedAmount = Round(totalCommittedAmount);
        ConsumedAmount = Round(consumedAmount);
        MinimumSpendAmount = minimumSpendAmount is { } minimum ? Round(minimum) : null;
    }

    /// <summary>
    /// Sets the percentage of the ceiling from which the balance warns.
    /// </summary>
    /// <param name="percent">The percentage (1 to 100).</param>
    /// <exception cref="ArgumentOutOfRangeException">The percentage is out of range.</exception>
    public void SetAlertThreshold(decimal percent)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(percent, 1m);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(percent, 100m);
        AlertThresholdPercent = Round(percent);
    }

    /// <summary>
    /// Sets the currency.
    /// </summary>
    /// <param name="currency">The ISO 4217 currency code.</param>
    /// <exception cref="ArgumentOutOfRangeException">The code is not three characters.</exception>
    public void SetCurrency(string currency)
    {
        var code = CatalogText.Required(currency, CurrencyLength, nameof(currency)).ToUpperInvariant();
        Currency = code.Length == CurrencyLength
            ? code
            : throw new ArgumentOutOfRangeException(nameof(currency), currency, "The currency must be three characters.");
    }

    /// <summary>
    /// Sets the payment terms and the incoterm.
    /// </summary>
    /// <param name="paymentTermsCode">The payment terms code, or <see langword="null"/>.</param>
    /// <param name="incoterms">The incoterm, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The incoterm is unknown.</exception>
    public void SetTerms(string? paymentTermsCode, string? incoterms)
    {
        if (incoterms is not null && !Sales.Incoterms.IsValid(incoterms))
        {
            throw new ArgumentOutOfRangeException(nameof(incoterms), incoterms, "Unknown incoterm.");
        }

        PaymentTermsCode = CatalogText.Optional(paymentTermsCode, PaymentTermsCodeMaxLength, nameof(paymentTermsCode));
        Incoterms = incoterms;
    }

    /// <summary>
    /// Sets the status.
    /// </summary>
    /// <param name="status">The status (see <see cref="SupplierContractStatuses"/>).</param>
    /// <exception cref="ArgumentOutOfRangeException">The status is unknown.</exception>
    public void ChangeStatus(string status) =>
        Status = SupplierContractStatuses.IsStorable(status)
            ? status
            : throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown contract status.");

    /// <summary>
    /// Locks or unlocks the contract against changes (done by a workflow).
    /// </summary>
    /// <param name="locked">Whether the contract is locked.</param>
    public void SetLocked(bool locked) => IsLocked = locked;

    /// <summary>
    /// Sets the renewal and notice terms and moves the notice deadline with them.
    /// </summary>
    /// <param name="autoRenew">Whether the contract renews itself.</param>
    /// <param name="noticePeriodDays">The notice period in days, or null.</param>
    /// <param name="renewalTermMonths">The renewal term in months, or null.</param>
    /// <param name="alertDaysBefore">The days before the end that raise an alert.</param>
    /// <exception cref="ArgumentOutOfRangeException">A term is outside its range.</exception>
    public void SetRenewalTerms(bool autoRenew, int? noticePeriodDays, int? renewalTermMonths, int alertDaysBefore)
    {
        if (noticePeriodDays is < 0 or > MaxTermDays)
        {
            throw new ArgumentOutOfRangeException(nameof(noticePeriodDays), noticePeriodDays, "The notice period must be between 0 and 3650 days.");
        }

        if (renewalTermMonths is < 1 or > MaxRenewalTermMonths)
        {
            throw new ArgumentOutOfRangeException(nameof(renewalTermMonths), renewalTermMonths, "The renewal term must be between 1 and 600 months.");
        }

        if (alertDaysBefore is < 0 or > MaxTermDays)
        {
            throw new ArgumentOutOfRangeException(nameof(alertDaysBefore), alertDaysBefore, "The alert window must be between 0 and 3650 days.");
        }

        AutoRenew = autoRenew;
        NoticePeriodDays = noticePeriodDays;
        RenewalTermMonths = renewalTermMonths;
        AlertDaysBefore = alertDaysBefore;
        RefreshNoticeDeadline();
    }

    /// <summary>
    /// Recomputes the last day to give notice: the end date minus the notice period, or none without a period.
    /// </summary>
    public void RefreshNoticeDeadline() =>
        NoticeDeadline = NoticePeriodDays is { } days ? EndsAt.AddDays(-days) : null;

    /// <summary>
    /// Records that notice was given, which stops the automatic renewal.
    /// </summary>
    /// <param name="givenAt">The moment notice was given.</param>
    public void RecordNotice(DateTime givenAt) => NoticeGivenAt = givenAt;

    /// <summary>
    /// Extends the contract up to a later end date; the notice given is cleared and the notice deadline moves.
    /// </summary>
    /// <param name="newEndsAt">The new end date, later than the current one.</param>
    /// <exception cref="ArgumentOutOfRangeException">The new end date is not after the current one.</exception>
    public void ExtendTo(DateOnly newEndsAt)
    {
        if (newEndsAt <= EndsAt)
        {
            throw new ArgumentOutOfRangeException(nameof(newEndsAt), newEndsAt, "The new end date must be after the current one.");
        }

        EndsAt = newEndsAt;
        NoticeGivenAt = null;
        RefreshNoticeDeadline();
    }

    /// <summary>
    /// Determines whether the contract covers a day.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns><see langword="true"/> when the day is inside the validity.</returns>
    public bool CoversDay(DateOnly day) => StartsAt <= day && EndsAt >= day;

    /// <summary>Corrects the consumed amount when a call-off order changes.</summary>
    /// <param name="delta">The difference, negative to give the amount back.</param>
    public void AdjustConsumption(decimal delta) => ConsumedAmount = Math.Max(0m, Round(ConsumedAmount + delta));

    /// <summary>
    /// Adds the net amount of a call-off order to the consumed amount.
    /// </summary>
    /// <param name="amount">The amount (zero or more).</param>
    /// <exception cref="ArgumentOutOfRangeException">The amount is negative.</exception>
    public void Consume(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        ConsumedAmount = Round(ConsumedAmount + amount);
    }

    /// <summary>
    /// Gives back the net amount of a call-off order that was cancelled or whose lines were replaced; the consumed amount
    /// never goes below zero.
    /// </summary>
    /// <param name="amount">The amount (zero or more).</param>
    /// <exception cref="ArgumentOutOfRangeException">The amount is negative.</exception>
    public void Unconsume(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        ConsumedAmount = Math.Max(0m, Round(ConsumedAmount - amount));
    }

    private static decimal Round(decimal value) => decimal.Round(value, 2, MidpointRounding.AwayFromZero);

    private static string RequireType(string contractType) =>
        SupplierContractTypes.IsValid(contractType)
            ? contractType
            : throw new ArgumentOutOfRangeException(nameof(contractType), contractType, "Unknown contract type.");

    private static void EnsurePeriod(DateOnly startsAt, DateOnly endsAt)
    {
        if (endsAt < startsAt)
        {
            throw new ArgumentOutOfRangeException(nameof(endsAt), "The contract cannot end before it starts.");
        }
    }
}
