// <copyright file="CreditLimit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Receivables;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A credit limit granted to a customer for a period (table "customer_credit_limits", Laravel "CustomerCreditLimit"): the
/// granted and insured amounts, the overdue tolerance and how an excess is handled. A new limit closes the previous one.
/// </summary>
/// <param name="customerId">The customer (a contact).</param>
/// <param name="currency">The currency of the amounts.</param>
/// <param name="grantedLimit">The granted limit.</param>
/// <param name="validFrom">The first day of validity.</param>
public sealed class CreditLimit(Guid customerId, string currency, decimal grantedLimit, DateOnly validFrom) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the insurer name.</summary>
    public const int InsurerNameMaxLength = 150;

    /// <summary>The maximum length of the policy number.</summary>
    public const int PolicyNumberMaxLength = 100;

    /// <summary>The maximum length of the notes.</summary>
    public const int NotesMaxLength = 2000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the customer.
    /// </summary>
    public Guid CustomerId { get; } = customerId;

    /// <summary>
    /// Gets the currency of the amounts.
    /// </summary>
    public string Currency { get; private set; } = NormalizeCurrency(currency);

    /// <summary>
    /// Gets the granted limit; zero means no ceiling.
    /// </summary>
    public decimal GrantedLimit { get; private set; } = RequireAmount(grantedLimit);

    /// <summary>
    /// Gets the insured limit.
    /// </summary>
    public decimal InsuredLimit { get; private set; }

    /// <summary>
    /// Gets the insurer.
    /// </summary>
    public string? InsurerName { get; private set; }

    /// <summary>
    /// Gets the policy number.
    /// </summary>
    public string? PolicyNumber { get; private set; }

    /// <summary>
    /// Gets the percentage of the insured limit the policy covers.
    /// </summary>
    public decimal CoveragePercentage { get; private set; }

    /// <summary>
    /// Gets the days of delay that breach the limit, or <see langword="null"/> for no check.
    /// </summary>
    public int? MaxOverdueDays { get; private set; }

    /// <summary>
    /// Gets the overdue amount tolerated before the overdue days breach the limit.
    /// </summary>
    public decimal OverdueToleranceAmount { get; private set; }

    /// <summary>
    /// Gets the reaction to a breach, a wire value of <see cref="CreditReactionPolicy"/>.
    /// </summary>
    public string ReactionPolicy { get; private set; } = CreditReactionPolicy.Warning.ToWire();

    /// <summary>
    /// Gets the first day of validity.
    /// </summary>
    public DateOnly ValidFrom { get; private set; } = validFrom;

    /// <summary>
    /// Gets the last day of validity, or <see langword="null"/> for an open end.
    /// </summary>
    public DateOnly? ValidTo { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the limit is active.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Gets the part of the insured limit the policy covers.
    /// </summary>
    /// <returns>The covered amount, rounded to cents.</returns>
    public decimal InsuredCover() => ReceivablesMath.Percent(InsuredLimit, CoveragePercentage);

    /// <summary>
    /// Determines whether the limit is in force on a day.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns><see langword="true"/> when active and the day is inside the period.</returns>
    public bool IsEffectiveOn(DateOnly day) => IsActive && ValidFrom <= day && (ValidTo is null || ValidTo >= day);

    /// <summary>
    /// Ends the period the day before a successor starts.
    /// </summary>
    /// <param name="lastDay">The last day of validity.</param>
    public void CloseOn(DateOnly lastDay) => ValidTo = lastDay;

    /// <summary>
    /// Replaces the figures and the period of the limit.
    /// </summary>
    /// <param name="terms">The new values.</param>
    public void Apply(CreditLimitTerms terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        Currency = NormalizeCurrency(terms.Currency);
        GrantedLimit = RequireAmount(terms.GrantedLimit);
        InsuredLimit = RequireAmount(terms.InsuredLimit);
        InsurerName = CatalogText.Optional(terms.InsurerName, InsurerNameMaxLength, nameof(terms));
        PolicyNumber = CatalogText.Optional(terms.PolicyNumber, PolicyNumberMaxLength, nameof(terms));
        CoveragePercentage = terms.CoveragePercentage;
        MaxOverdueDays = terms.MaxOverdueDays;
        OverdueToleranceAmount = RequireAmount(terms.OverdueToleranceAmount);
        ReactionPolicy = terms.ReactionPolicy.ToWire();
        ValidFrom = terms.ValidFrom;
        ValidTo = terms.ValidTo;
        IsActive = terms.IsActive;
        Notes = CatalogText.Optional(terms.Notes, NotesMaxLength, nameof(terms));
    }

    /// <summary>
    /// Gets the terms of the limit as they are stored.
    /// </summary>
    /// <returns>The terms.</returns>
    public CreditLimitTerms ToTerms() => new(
        Currency,
        GrantedLimit,
        InsuredLimit,
        InsurerName,
        PolicyNumber,
        CoveragePercentage,
        MaxOverdueDays,
        OverdueToleranceAmount,
        ReceivablesWire.ParsePolicy(ReactionPolicy),
        ValidFrom,
        ValidTo,
        IsActive,
        Notes);

    /// <summary>
    /// Converts the limit into the immutable record the credit calculators work on.
    /// </summary>
    /// <returns>The record.</returns>
    public CustomerCreditLimit ToCalculatorLimit() => new(
        Id,
        CustomerId,
        Currency,
        GrantedLimit,
        InsuredLimit,
        InsuredCover(),
        InsurerName,
        PolicyNumber,
        CoveragePercentage,
        MaxOverdueDays,
        OverdueToleranceAmount,
        ReceivablesWire.ParsePolicy(ReactionPolicy),
        ValidFrom,
        ValidTo,
        IsActive,
        Notes);

    private static string NormalizeCurrency(string currency)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        var trimmed = currency.Trim();
        return trimmed.Length == 3
            ? trimmed.ToUpperInvariant()
            : throw new ArgumentOutOfRangeException(nameof(currency), currency, "The currency must be a three-letter ISO 4217 code.");
    }

    private static decimal RequireAmount(decimal amount) => amount >= 0m
        ? amount
        : throw new ArgumentOutOfRangeException(nameof(amount), amount, "The amount cannot be negative.");
}
