// <copyright file="PaymentTerm.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// A payment term (table "payment_terms"): net days, optional end-of-month rule, early-payment discount and
/// installments. Shared rows have no tenant and are read-only for tenant users.
/// </summary>
/// <param name="code">The code (trimmed, at most <see cref="PaymentTerm.CodeMaxLength"/> characters).</param>
/// <param name="name">The name (trimmed, at most <see cref="PaymentTerm.NameMaxLength"/> characters).</param>
public sealed class PaymentTerm(string code, string name) : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>
    /// The maximum length of the code.
    /// </summary>
    public const int CodeMaxLength = 20;

    /// <summary>
    /// The maximum length of the name.
    /// </summary>
    public const int NameMaxLength = 100;

    /// <summary>
    /// The default number of days.
    /// </summary>
    public const int DefaultDays = 30;

    /// <summary>
    /// The largest number of days.
    /// </summary>
    public const int MaxDays = 365;

    /// <summary>
    /// The code of an invalid early-payment discount.
    /// </summary>
    public const string InvalidDiscountCode = "payment_term_invalid_discount";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the code, unique per tenant.
    /// </summary>
    public string Code { get; private set; } = CatalogText.Required(code, CodeMaxLength, nameof(code));

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; private set; } = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>
    /// Gets the net days after the base date.
    /// </summary>
    public int Days { get; private set; } = DefaultDays;

    /// <summary>
    /// Gets a value indicating whether the due date moves to the end of its month.
    /// </summary>
    public bool EndOfMonth { get; private set; }

    /// <summary>
    /// Gets the early-payment discount percentage (greater than 0 and at most 100), when any.
    /// </summary>
    public decimal? DiscountPercent { get; private set; }

    /// <summary>
    /// Gets the days within which the early-payment discount applies, when any.
    /// </summary>
    public int? DiscountDays { get; private set; }

    /// <summary>
    /// Gets the SDI payment-terms code (see <see cref="SdiPaymentTermsCodes"/>), when any.
    /// </summary>
    public string? SdiTermsCode { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Changes the code.
    /// </summary>
    /// <param name="code">The new code.</param>
    public void Recode(string code) => Code = CatalogText.Required(code, CodeMaxLength, nameof(code));

    /// <summary>
    /// Renames the term.
    /// </summary>
    /// <param name="name">The new name.</param>
    public void Rename(string name) => Name = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>
    /// Sets the net days; a missing value restores <see cref="DefaultDays"/>.
    /// </summary>
    /// <param name="days">The days (0 to <see cref="MaxDays"/>), or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The days are out of range.</exception>
    public void ChangeDays(int? days)
    {
        var value = days ?? DefaultDays;
        if (value is < 0 or > MaxDays)
        {
            throw new ArgumentOutOfRangeException(nameof(days), days, "The days must be between 0 and 365.");
        }

        Days = value;
    }

    /// <summary>
    /// Enables or disables the end-of-month rule.
    /// </summary>
    /// <param name="endOfMonth">The new state.</param>
    public void SetEndOfMonth(bool endOfMonth) => EndOfMonth = endOfMonth;

    /// <summary>
    /// Sets the early-payment discount: both values or none.
    /// </summary>
    /// <param name="percent">The percentage (greater than 0, at most 100), or <see langword="null"/> to clear.</param>
    /// <param name="days">The days (not negative), or <see langword="null"/> to clear.</param>
    /// <exception cref="BusinessRuleViolationException">Only one value is supplied or a value is out of range.</exception>
    public void SetDiscount(decimal? percent, int? days)
    {
        if (percent is null && days is null)
        {
            DiscountPercent = null;
            DiscountDays = null;
            return;
        }

        if (percent is null or <= 0 or > 100 || days is null or < 0)
        {
            throw new BusinessRuleViolationException(InvalidDiscountCode, "The early-payment discount needs a percentage in (0, 100] and a non-negative number of days.");
        }

        DiscountPercent = percent;
        DiscountDays = days;
    }

    /// <summary>
    /// Sets the SDI payment-terms code.
    /// </summary>
    /// <param name="code">The code, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The code is not supported.</exception>
    public void SetSdiTermsCode(string? code)
    {
        if (code is not null && !SdiPaymentTermsCodes.IsValid(code))
        {
            throw new ArgumentOutOfRangeException(nameof(code), code, "Unknown SDI payment-terms code.");
        }

        SdiTermsCode = code;
    }
}
