// <copyright file="SubscriptionPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// A plan of the subscription billing module (table "sub_plans", Laravel "SubscriptionPlan"): a price model with its interval, trial,
/// setup fee, VAT rate, renewal increase and ledger accounts. Prices and tiers are fixed once created; names, availability, VAT rate,
/// trial, renewal increase and accounts can change.
/// </summary>
public sealed class SubscriptionPlan : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest plan code.</summary>
    public const int CodeMaxLength = 50;

    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 150;

    /// <summary>The longest description.</summary>
    public const int DescriptionMaxLength = 5000;

    /// <summary>The length of a currency code.</summary>
    public const int CurrencyLength = 3;

    /// <summary>
    /// Initializes a new instance of the <see cref="SubscriptionPlan"/> class, available.
    /// </summary>
    /// <param name="planCode">The code, unique in the company.</param>
    /// <param name="name">The name.</param>
    /// <param name="terms">The commercial terms.</param>
    public SubscriptionPlan(string planCode, string name, SubscriptionPlanTerms terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        PlanCode = CatalogText.Required(planCode, CodeMaxLength, nameof(planCode));
        Name = CatalogText.Required(name, NameMaxLength, nameof(name));
        Description = CatalogText.Optional(terms.Description, DescriptionMaxLength, nameof(terms));
        BillingInterval = BillingIntervals.MonthsOf(terms.BillingInterval) > 0 ? terms.BillingInterval : throw new ArgumentOutOfRangeException(nameof(terms), terms.BillingInterval, "Unknown billing interval.");
        IntervalCount = Math.Max(1, terms.IntervalCount);
        BillingAlignment = BillingAlignments.All.Contains(terms.BillingAlignment, StringComparer.Ordinal) ? terms.BillingAlignment : throw new ArgumentOutOfRangeException(nameof(terms), terms.BillingAlignment, "Unknown billing alignment.");
        PricingModel = PricingModels.All.Contains(terms.PricingModel, StringComparer.Ordinal) ? PricingModels.Stored(terms.PricingModel) : throw new ArgumentOutOfRangeException(nameof(terms), terms.PricingModel, "Unknown pricing model.");
        Currency = CatalogText.Required(terms.Currency, CurrencyLength, nameof(terms)).ToUpperInvariant();
        SetupFee = SubscriptionMoney.Round2(terms.SetupFee);
        BasePrice = SubscriptionMoney.Round4(terms.BasePrice);
        TaxRate = terms.TaxRate is { } rate ? SubscriptionMoney.Round2(rate) : null;
        TrialPeriodDays = terms.TrialPeriodDays;
        MinCommitmentCycles = Math.Max(1, terms.MinCommitmentCycles);
        RenewalPriceIncreasePercent = SubscriptionMoney.Round4(terms.RenewalPriceIncreasePercent);
        RevenueAccountId = terms.RevenueAccountId;
        DeferredRevenueAccountId = terms.DeferredRevenueAccountId;
        Translations = terms.Translations;
        Metadata = terms.Metadata;
        IsActive = true;
    }

    /// <summary>Initializes a new instance of the <see cref="SubscriptionPlan"/> class for the persistence layer.</summary>
    private SubscriptionPlan()
    {
        PlanCode = string.Empty;
        Name = string.Empty;
        BillingInterval = BillingIntervals.Monthly;
        BillingAlignment = BillingAlignments.Anniversary;
        PricingModel = PricingModels.FlatFee;
        Currency = "EUR";
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the code.</summary>
    public string PlanCode { get; }

    /// <summary>Gets the name.</summary>
    public string Name { get; private set; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; private set; }

    /// <summary>Gets the billing interval.</summary>
    public string BillingInterval { get; }

    /// <summary>Gets the number of intervals of a billing period.</summary>
    public int IntervalCount { get; }

    /// <summary>Gets how the periods are aligned.</summary>
    public string BillingAlignment { get; }

    /// <summary>Gets the pricing model.</summary>
    public string PricingModel { get; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; }

    /// <summary>Gets the setup fee.</summary>
    public decimal SetupFee { get; }

    /// <summary>Gets the base price of a period.</summary>
    public decimal BasePrice { get; }

    /// <summary>Gets the VAT rate of the next invoices.</summary>
    public decimal? TaxRate { get; private set; }

    /// <summary>Gets the days of the free trial.</summary>
    public int TrialPeriodDays { get; private set; }

    /// <summary>Gets the billing cycles a subscription commits to.</summary>
    public int MinCommitmentCycles { get; }

    /// <summary>Gets the price increase of a renewal, in percent.</summary>
    public decimal RenewalPriceIncreasePercent { get; private set; }

    /// <summary>Gets the revenue account.</summary>
    public Guid? RevenueAccountId { get; private set; }

    /// <summary>Gets the deferred revenue account.</summary>
    public Guid? DeferredRevenueAccountId { get; private set; }

    /// <summary>Gets a value indicating whether new subscriptions can use the plan.</summary>
    public bool IsActive { get; private set; }

    /// <summary>Gets the translations, as JSON.</summary>
    public string? Translations { get; }

    /// <summary>Gets the free metadata, as JSON.</summary>
    public string? Metadata { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Renames the plan.</summary>
    /// <param name="name">The name.</param>
    public void Rename(string name) => Name = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>Changes the description.</summary>
    /// <param name="description">The description, or <see langword="null"/> to clear it.</param>
    public void Describe(string? description) => Description = CatalogText.Optional(description, DescriptionMaxLength, nameof(description));

    /// <summary>Makes the plan available or not.</summary>
    /// <param name="active">Whether new subscriptions can use the plan.</param>
    public void SetActive(bool active) => IsActive = active;

    /// <summary>Changes the VAT rate of the next invoices.</summary>
    /// <param name="taxRate">The rate in percent, or <see langword="null"/>.</param>
    public void SetTaxRate(decimal? taxRate) => TaxRate = taxRate is { } rate ? SubscriptionMoney.Round2(rate) : null;

    /// <summary>Changes the free trial.</summary>
    /// <param name="days">The days.</param>
    public void SetTrialPeriodDays(int days) => TrialPeriodDays = days;

    /// <summary>Changes the price increase of a renewal.</summary>
    /// <param name="percent">The increase in percent.</param>
    public void SetRenewalPriceIncrease(decimal percent) => RenewalPriceIncreasePercent = SubscriptionMoney.Round4(percent);

    /// <summary>Changes the revenue account.</summary>
    /// <param name="accountId">The account, or <see langword="null"/>.</param>
    public void SetRevenueAccount(Guid? accountId) => RevenueAccountId = accountId;

    /// <summary>Changes the deferred revenue account.</summary>
    /// <param name="accountId">The account, or <see langword="null"/>.</param>
    public void SetDeferredRevenueAccount(Guid? accountId) => DeferredRevenueAccountId = accountId;
}
