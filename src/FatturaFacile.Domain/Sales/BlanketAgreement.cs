// <copyright file="BlanketAgreement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A blanket agreement, or call-off contract (table "blanket_agreements"): a customer commits to a quantity or an amount over a
/// validity period and releases it in call-off sales orders priced from the contract. The number comes from the gapless
/// series of the tenant; the status follows <see cref="BlanketAgreementStatuses"/>.
/// </summary>
/// <param name="contactId">The customer contact.</param>
/// <param name="agreementNumber">The number taken from the blanket agreement series.</param>
/// <param name="agreementType">The way the agreement is consumed (see <see cref="BlanketAgreementTypes"/>).</param>
/// <param name="validFrom">The first day of validity.</param>
/// <param name="validTo">The last day of validity (not before the first one).</param>
public sealed class BlanketAgreement(Guid contactId, string agreementNumber, string agreementType, DateOnly validFrom, DateOnly validTo)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the agreement number.
    /// </summary>
    public const int NumberMaxLength = 255;

    /// <summary>
    /// The maximum length of the payment terms.
    /// </summary>
    public const int PaymentTermsMaxLength = 100;

    /// <summary>
    /// The maximum length of the incoterms.
    /// </summary>
    public const int IncotermsMaxLength = 20;

    /// <summary>
    /// The currency of an agreement created without one.
    /// </summary>
    public const string DefaultCurrency = "EUR";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the number taken from the blanket agreement series.
    /// </summary>
    public string AgreementNumber { get; } = CatalogText.Required(agreementNumber, NumberMaxLength, nameof(agreementNumber));

    /// <summary>
    /// Gets the customer contact.
    /// </summary>
    public Guid ContactId { get; } = contactId;

    /// <summary>
    /// Gets the ISO 4217 currency code.
    /// </summary>
    public string CurrencyCode { get; private set; } = DefaultCurrency;

    /// <summary>
    /// Gets the units of the accounting currency for one unit of the agreement currency.
    /// </summary>
    public decimal ExchangeRate { get; private set; } = 1m;

    /// <summary>
    /// Gets the way the agreement is consumed (see <see cref="BlanketAgreementTypes"/>).
    /// </summary>
    public string AgreementType { get; } = RequireType(agreementType);

    /// <summary>
    /// Gets the first day of validity.
    /// </summary>
    public DateOnly ValidFrom { get; private set; } = validFrom;

    /// <summary>
    /// Gets the last day of validity.
    /// </summary>
    public DateOnly ValidTo { get; private set; } = RequirePeriod(validFrom, validTo);

    /// <summary>
    /// Gets the status (see <see cref="BlanketAgreementStatuses"/>).
    /// </summary>
    public string Status { get; private set; } = BlanketAgreementStatuses.Draft;

    /// <summary>
    /// Gets the committed amount: the sum of the line amounts, or the amount of a value based agreement.
    /// </summary>
    public decimal TotalCommittedAmount { get; private set; }

    /// <summary>
    /// Gets the amount called off so far.
    /// </summary>
    public decimal TotalCalledOffAmount { get; private set; }

    /// <summary>
    /// Gets how a call-off is priced (see <see cref="BlanketPricingLockModes"/>).
    /// </summary>
    public string PricingLockMode { get; private set; } = BlanketPricingLockModes.FixedContractPrice;

    /// <summary>
    /// Gets the percentage a release may exceed the balance by.
    /// </summary>
    public decimal OverReleaseTolerancePercent { get; private set; }

    /// <summary>
    /// Gets the payment terms a call-off order inherits.
    /// </summary>
    public string? PaymentTerms { get; private set; }

    /// <summary>
    /// Gets the incoterms of the agreement.
    /// </summary>
    public string? Incoterms { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the agreement this one renews.
    /// </summary>
    public Guid? RenewedFromId { get; private set; }

    /// <summary>
    /// Gets the time the agreement was activated (the last activation).
    /// </summary>
    public DateTime? ActivatedAt { get; private set; }

    /// <summary>
    /// Gets the time the agreement was closed.
    /// </summary>
    public DateTime? ClosedAt { get; private set; }

    /// <summary>
    /// Gets the amount not called off yet (it can be negative within the over-release tolerance).
    /// </summary>
    public decimal RemainingAmount => BlanketAgreementMath.Truncate(TotalCommittedAmount - TotalCalledOffAmount);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the commercial terms of the agreement.
    /// </summary>
    /// <param name="currencyCode">The ISO 4217 currency code.</param>
    /// <param name="exchangeRate">The exchange rate (greater than zero).</param>
    /// <param name="pricingLockMode">How a call-off is priced.</param>
    /// <param name="tolerancePercent">The over-release tolerance percentage (0 to 100).</param>
    /// <param name="paymentTerms">The payment terms, or <see langword="null"/>.</param>
    /// <param name="incoterms">The incoterms, or <see langword="null"/>.</param>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentException">The currency, the mode or a text is not valid.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The rate or the tolerance is out of range.</exception>
    public void SetTerms(string currencyCode, decimal exchangeRate, string pricingLockMode, decimal tolerancePercent, string? paymentTerms, string? incoterms, string? notes)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(exchangeRate, 0m);
        if (!BlanketPricingLockModes.All.Contains(pricingLockMode, StringComparer.Ordinal))
        {
            throw new ArgumentException("The pricing lock mode is not valid.", nameof(pricingLockMode));
        }

        if (tolerancePercent is < 0m or > 100m)
        {
            throw new ArgumentOutOfRangeException(nameof(tolerancePercent), tolerancePercent, "The tolerance must be between 0 and 100.");
        }

        var currency = currencyCode.Trim().ToUpperInvariant();
        CurrencyCode = currency.Length == 3 ? currency : throw new ArgumentException("The currency must have three characters.", nameof(currencyCode));
        ExchangeRate = exchangeRate;
        PricingLockMode = pricingLockMode;
        OverReleaseTolerancePercent = tolerancePercent;
        PaymentTerms = CatalogText.Optional(paymentTerms, PaymentTermsMaxLength, nameof(paymentTerms));
        Incoterms = CatalogText.Optional(incoterms, IncotermsMaxLength, nameof(incoterms));
        Notes = CatalogText.Optional(notes, int.MaxValue, nameof(notes));
    }

    /// <summary>
    /// Changes the validity period.
    /// </summary>
    /// <param name="from">The first day of validity.</param>
    /// <param name="to">The last day of validity (not before the first one).</param>
    /// <exception cref="ArgumentException">The end is before the start.</exception>
    public void ChangeValidity(DateOnly from, DateOnly to)
    {
        ValidTo = RequirePeriod(from, to);
        ValidFrom = from;
    }

    /// <summary>
    /// Links the agreement to the one it renews.
    /// </summary>
    /// <param name="renewedFromId">The renewed agreement.</param>
    public void LinkRenewal(Guid renewedFromId) => RenewedFromId = renewedFromId;

    /// <summary>
    /// Stores the committed amount.
    /// </summary>
    /// <param name="amount">The amount (not negative).</param>
    public void SetCommitted(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        TotalCommittedAmount = BlanketAgreementMath.Truncate(amount);
    }

    /// <summary>
    /// Moves the agreement along its life cycle.
    /// </summary>
    /// <param name="target">The target status ("active", "suspended" or "closed").</param>
    /// <param name="at">The time of the move.</param>
    /// <exception cref="InvalidOperationException">The life cycle does not allow the move (check <see cref="CanMoveTo"/>).</exception>
    public void MoveTo(string target, DateTime at)
    {
        if (!CanMoveTo(target))
        {
            throw new InvalidOperationException($"A blanket agreement cannot go from {Status} to {target}.");
        }

        Status = target;
        if (string.Equals(target, BlanketAgreementStatuses.Active, StringComparison.Ordinal))
        {
            ActivatedAt = at;
        }
        else if (string.Equals(target, BlanketAgreementStatuses.Closed, StringComparison.Ordinal))
        {
            ClosedAt = at;
        }
    }

    /// <summary>
    /// Determines whether the life cycle allows moving the agreement to a status.
    /// </summary>
    /// <param name="target">The target status.</param>
    /// <returns><see langword="true"/> when the move is allowed.</returns>
    public bool CanMoveTo(string target) => BlanketAgreementStatuses.CanMove(Status, target);

    /// <summary>
    /// Adds the amount of a call-off to the amount called off.
    /// </summary>
    /// <param name="amount">The amount (not negative).</param>
    public void AddCalledOff(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        TotalCalledOffAmount = BlanketAgreementMath.Truncate(TotalCalledOffAmount + amount);
    }

    /// <summary>
    /// Gives an amount back (a cancelled call-off); the total never goes below zero.
    /// </summary>
    /// <param name="amount">The amount (not negative).</param>
    public void RestoreCalledOff(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        TotalCalledOffAmount = BlanketAgreementMath.FloorZero(BlanketAgreementMath.Truncate(TotalCalledOffAmount - amount));
    }

    /// <summary>
    /// Marks an active agreement as exhausted.
    /// </summary>
    public void MarkExhausted()
    {
        if (string.Equals(Status, BlanketAgreementStatuses.Active, StringComparison.Ordinal))
        {
            Status = BlanketAgreementStatuses.Exhausted;
        }
    }

    /// <summary>
    /// Returns an exhausted agreement to active once it has balance again.
    /// </summary>
    public void ResumeFromExhausted()
    {
        if (string.Equals(Status, BlanketAgreementStatuses.Exhausted, StringComparison.Ordinal))
        {
            Status = BlanketAgreementStatuses.Active;
        }
    }

    /// <summary>
    /// Marks an active or suspended agreement as expired.
    /// </summary>
    /// <returns><see langword="true"/> when the status changed.</returns>
    public bool Expire()
    {
        if (Status is not (BlanketAgreementStatuses.Active or BlanketAgreementStatuses.Suspended))
        {
            return false;
        }

        Status = BlanketAgreementStatuses.Expired;
        return true;
    }

    private static string RequireType(string agreementType)
    {
        ArgumentNullException.ThrowIfNull(agreementType);
        return BlanketAgreementTypes.All.Contains(agreementType, StringComparer.Ordinal)
            ? agreementType
            : throw new ArgumentOutOfRangeException(nameof(agreementType), agreementType, "The agreement type is not valid.");
    }

    private static DateOnly RequirePeriod(DateOnly from, DateOnly to) =>
        to >= from ? to : throw new ArgumentException("The end of the validity cannot be before its start.", nameof(to));
}
