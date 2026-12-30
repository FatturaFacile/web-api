// <copyright file="LedgerVatCode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A VAT code of the tenant (table "vat_codes", Laravel "Modules\GeneralLedger\Models\VatCode"): the rate and the treatment of a VAT
/// line. The codes of a country are imported from a VAT code pack.
/// </summary>
public sealed class LedgerVatCode : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the code.
    /// </summary>
    public const int CodeMaxLength = 30;

    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 255;

    /// <summary>
    /// The length of an ISO country code.
    /// </summary>
    public const int CountryLength = 2;

    /// <summary>
    /// The maximum length of the nature and of the ESTV box.
    /// </summary>
    public const int NatureMaxLength = 30;

    /// <summary>
    /// The highest rate in percent.
    /// </summary>
    public const decimal MaxRate = 100m;

    /// <summary>
    /// Initializes a new instance of the <see cref="LedgerVatCode"/> class.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <param name="description">The description.</param>
    /// <param name="countryIso">The ISO country.</param>
    /// <param name="rate">The rate in percent.</param>
    /// <exception cref="ArgumentOutOfRangeException">The rate is outside 0 to 100.</exception>
    public LedgerVatCode(string code, string? description, string countryIso, decimal rate)
    {
        if (rate is < 0 or > MaxRate)
        {
            throw new ArgumentOutOfRangeException(nameof(rate), rate, "A rate is between 0 and 100.");
        }

        Code = CatalogText.Required(code, CodeMaxLength, nameof(code));
        Description = CatalogText.Optional(description, DescriptionMaxLength, nameof(description));
        CountryIso = CatalogText.Required(countryIso, CountryLength, nameof(countryIso)).ToUpperInvariant();
        Rate = Math.Round(rate, 2, MidpointRounding.AwayFromZero);
        TaxRatePercent = Rate;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the code.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the ISO country.
    /// </summary>
    public string CountryIso { get; }

    /// <summary>
    /// Gets the rate in percent.
    /// </summary>
    public decimal Rate { get; private set; }

    /// <summary>
    /// Gets the tax rate in percent.
    /// </summary>
    public decimal? TaxRatePercent { get; private set; }

    /// <summary>
    /// Gets the nature of an operation without VAT.
    /// </summary>
    public string? Nature { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the code is a split payment.
    /// </summary>
    public bool IsSplitPayment { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the code is a reverse charge.
    /// </summary>
    public bool IsReverseCharge { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the code can be used.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets the flat rate of the Swiss net tax rate method.
    /// </summary>
    public decimal? SssRatePercent { get; private set; }

    /// <summary>
    /// Gets the Swiss ESTV box.
    /// </summary>
    public string? EstvBox { get; private set; }

    /// <summary>
    /// Gets the output VAT account of the code, if it has its own.
    /// </summary>
    public Guid? SalesTaxAccountId { get; private set; }

    /// <summary>
    /// Gets the input VAT account of the code, if it has its own.
    /// </summary>
    public Guid? PurchaseTaxAccountId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Changes the description and the rate.</summary>
    /// <param name="description">The description.</param>
    /// <param name="rate">The rate, between 0 and 100.</param>
    /// <exception cref="ArgumentOutOfRangeException">The rate is outside 0 to 100.</exception>
    public void Revise(string? description, decimal rate)
    {
        if (rate is < 0 or > MaxRate)
        {
            throw new ArgumentOutOfRangeException(nameof(rate), rate, "A rate is between 0 and 100.");
        }

        Description = CatalogText.Optional(description, DescriptionMaxLength, nameof(description));
        Rate = Math.Round(rate, 2, MidpointRounding.AwayFromZero);
        TaxRatePercent = Rate;
    }

    /// <summary>Turns the code on or off.</summary>
    /// <param name="active">Whether the code is usable.</param>
    public void SetActive(bool active) => IsActive = active;

    /// <summary>
    /// Sets the tax accounts of the code.
    /// </summary>
    /// <param name="salesTaxAccountId">The output VAT account.</param>
    /// <param name="purchaseTaxAccountId">The input VAT account.</param>
    public void SetTaxAccounts(Guid? salesTaxAccountId, Guid? purchaseTaxAccountId)
    {
        SalesTaxAccountId = salesTaxAccountId;
        PurchaseTaxAccountId = purchaseTaxAccountId;
    }

    /// <summary>
    /// Sets the treatment of the code.
    /// </summary>
    /// <param name="nature">The nature of an operation without VAT.</param>
    /// <param name="isSplitPayment">Whether the code is a split payment.</param>
    /// <param name="isReverseCharge">Whether the code is a reverse charge.</param>
    /// <param name="sssRatePercent">The flat rate of the Swiss net tax rate method.</param>
    /// <param name="estvBox">The Swiss ESTV box.</param>
    public void SetTreatment(string? nature, bool isSplitPayment, bool isReverseCharge, decimal? sssRatePercent, string? estvBox)
    {
        Nature = CatalogText.Optional(nature, NatureMaxLength, nameof(nature));
        IsSplitPayment = isSplitPayment;
        IsReverseCharge = isReverseCharge;
        SssRatePercent = sssRatePercent;
        EstvBox = CatalogText.Optional(estvBox, NatureMaxLength, nameof(estvBox));
    }
}
