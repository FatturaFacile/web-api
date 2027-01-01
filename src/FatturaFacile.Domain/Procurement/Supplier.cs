// <copyright file="Supplier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The procurement master data of a supplier (table "suppliers"). The supplier shares its identifier with its contact (as in
/// Laravel, which keys the supplier by the contact it extends), so purchase orders, invoices and RFQ invitations that point at the
/// supplier contact point at this record too.
/// </summary>
public sealed class Supplier : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// The maximum length of the supplier code.
    /// </summary>
    public const int CodeMaxLength = 50;

    /// <summary>
    /// The maximum length of the company name.
    /// </summary>
    public const int NameMaxLength = 255;

    /// <summary>
    /// The maximum length of the VAT number and of the fiscal code.
    /// </summary>
    public const int IdentifierMaxLength = 50;

    /// <summary>
    /// The length of an ISO 4217 currency code.
    /// </summary>
    public const int CurrencyLength = 3;

    /// <summary>
    /// The maximum length of the payment terms code.
    /// </summary>
    public const int PaymentTermsCodeMaxLength = 50;

    /// <summary>
    /// The maximum length of the status.
    /// </summary>
    public const int StatusMaxLength = 50;

    /// <summary>
    /// The maximum length of the reason of a suspension.
    /// </summary>
    public const int SuspensionReasonMaxLength = 500;

    /// <summary>
    /// The currency of a supplier registered without one.
    /// </summary>
    public const string DefaultCurrency = "EUR";

    /// <summary>
    /// The empty JSON object, the value of the free-form metadata of a new supplier.
    /// </summary>
    public const string EmptyMetadata = "{}";

    /// <summary>
    /// Initializes a new instance of the <see cref="Supplier"/> class.
    /// </summary>
    /// <param name="contactId">The contact the supplier extends; it becomes the identifier of the supplier.</param>
    /// <param name="supplierCode">The code, unique inside the tenant.</param>
    /// <param name="companyName">The company name.</param>
    public Supplier(Guid contactId, string supplierCode, string companyName)
    {
        AssignId(contactId);
        ContactId = contactId;
        SupplierCode = CatalogText.Required(supplierCode, CodeMaxLength, nameof(supplierCode));
        CompanyName = CatalogText.Required(companyName, NameMaxLength, nameof(companyName));
    }

    private Supplier()
    {
        SupplierCode = string.Empty;
        CompanyName = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the contact the supplier extends (null once the contact was removed).
    /// </summary>
    public Guid? ContactId { get; private set; }

    /// <summary>
    /// Gets the category of the supplier.
    /// </summary>
    public Guid? SupplierCategoryId { get; private set; }

    /// <summary>
    /// Gets the supplier code.
    /// </summary>
    public string SupplierCode { get; private set; }

    /// <summary>
    /// Gets the company name.
    /// </summary>
    public string CompanyName { get; private set; }

    /// <summary>
    /// Gets the VAT number.
    /// </summary>
    public string? VatNumber { get; private set; }

    /// <summary>
    /// Gets the fiscal code.
    /// </summary>
    public string? FiscalCode { get; private set; }

    /// <summary>
    /// Gets the currency of the supplier.
    /// </summary>
    public string Currency { get; private set; } = DefaultCurrency;

    /// <summary>
    /// Gets the payment terms code.
    /// </summary>
    public string? PaymentTermsCode { get; private set; }

    /// <summary>
    /// Gets the incoterm (see <see cref="Sales.Incoterms"/>).
    /// </summary>
    public string? Incoterms { get; private set; }

    /// <summary>
    /// Gets the record status (see <see cref="SupplierStatuses"/>).
    /// </summary>
    public string Status { get; private set; } = SupplierStatuses.Active;

    /// <summary>
    /// Gets a value indicating whether the supplier is on the approved vendor list.
    /// </summary>
    public bool IsApprovedVendor { get; private set; }

    /// <summary>
    /// Gets the credit limit granted by the supplier.
    /// </summary>
    public decimal CreditLimit { get; private set; }

    /// <summary>
    /// Gets the rating letter (see <see cref="SupplierRatings"/>).
    /// </summary>
    public string Rating { get; private set; } = SupplierRatings.B;

    /// <summary>
    /// Gets a value indicating whether a workflow locked the supplier against changes.
    /// </summary>
    public bool IsLocked { get; private set; }

    /// <summary>
    /// Gets the free-form metadata as a JSON object.
    /// </summary>
    public string Metadata { get; private set; } = EmptyMetadata;

    /// <summary>
    /// Gets the qualification status (see <see cref="SupplierQualificationStatuses"/>).
    /// </summary>
    public string QualificationStatus { get; private set; } = SupplierQualificationStatuses.Qualified;

    /// <summary>
    /// Gets the day the supplier was last qualified.
    /// </summary>
    public DateOnly? QualifiedAt { get; private set; }

    /// <summary>
    /// Gets the day the qualification has to be reviewed.
    /// </summary>
    public DateOnly? QualificationReviewDate { get; private set; }

    /// <summary>
    /// Gets the over-receipt tolerance of the supplier in percent, overriding the tenant setting.
    /// </summary>
    public decimal? OverReceiptTolerancePercent { get; private set; }

    /// <summary>
    /// Gets the invoice price tolerance of the supplier in percent, overriding the tenant setting.
    /// </summary>
    public decimal? PriceTolerancePercent { get; private set; }

    /// <summary>
    /// Gets the numeric rating score of the last vendor rating.
    /// </summary>
    public decimal? RatingScore { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Sets the identity of the supplier.
    /// </summary>
    /// <param name="supplierCode">The supplier code.</param>
    /// <param name="companyName">The company name.</param>
    /// <param name="vatNumber">The VAT number, or <see langword="null"/>.</param>
    /// <param name="fiscalCode">The fiscal code, or <see langword="null"/>.</param>
    public void SetIdentity(string supplierCode, string companyName, string? vatNumber, string? fiscalCode)
    {
        SupplierCode = CatalogText.Required(supplierCode, CodeMaxLength, nameof(supplierCode));
        CompanyName = CatalogText.Required(companyName, NameMaxLength, nameof(companyName));
        VatNumber = CatalogText.Optional(vatNumber, IdentifierMaxLength, nameof(vatNumber));
        FiscalCode = CatalogText.Optional(fiscalCode, IdentifierMaxLength, nameof(fiscalCode));
    }

    /// <summary>
    /// Sets the commercial terms of the supplier.
    /// </summary>
    /// <param name="currency">The ISO 4217 currency code.</param>
    /// <param name="paymentTermsCode">The payment terms code, or <see langword="null"/>.</param>
    /// <param name="incoterms">The incoterm, or <see langword="null"/>.</param>
    /// <param name="creditLimit">The credit limit (zero or more).</param>
    /// <param name="rating">The rating letter.</param>
    /// <exception cref="ArgumentOutOfRangeException">The currency, the credit limit, the incoterm or the rating is invalid.</exception>
    public void SetCommercialTerms(string currency, string? paymentTermsCode, string? incoterms, decimal creditLimit, string rating)
    {
        var code = CatalogText.Required(currency, CurrencyLength, nameof(currency)).ToUpperInvariant();
        if (code.Length != CurrencyLength)
        {
            throw new ArgumentOutOfRangeException(nameof(currency), currency, "The currency must be three characters.");
        }

        if (creditLimit < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(creditLimit), creditLimit, "The credit limit cannot be negative.");
        }

        if (incoterms is not null && !Sales.Incoterms.IsValid(incoterms))
        {
            throw new ArgumentOutOfRangeException(nameof(incoterms), incoterms, "Unknown incoterm.");
        }

        if (!SupplierRatings.IsValid(rating))
        {
            throw new ArgumentOutOfRangeException(nameof(rating), rating, "Unknown rating.");
        }

        Currency = code;
        PaymentTermsCode = CatalogText.Optional(paymentTermsCode, PaymentTermsCodeMaxLength, nameof(paymentTermsCode));
        Incoterms = incoterms;
        CreditLimit = decimal.Round(creditLimit, 2, MidpointRounding.AwayFromZero);
        Rating = rating;
    }

    /// <summary>
    /// Links the supplier to a category.
    /// </summary>
    /// <param name="categoryId">The category, or <see langword="null"/>.</param>
    public void SetCategory(Guid? categoryId) => SupplierCategoryId = categoryId;

    /// <summary>
    /// Links the supplier to a contact.
    /// </summary>
    /// <param name="contactId">The contact, or <see langword="null"/>.</param>
    public void SetContact(Guid? contactId) => ContactId = contactId;

    /// <summary>
    /// Sets the free-form metadata.
    /// </summary>
    /// <param name="json">The JSON object.</param>
    public void SetMetadata(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        Metadata = json;
    }

    /// <summary>
    /// Sets the record status.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when the status changed.</returns>
    public bool ChangeStatus(string status)
    {
        var next = CatalogText.Required(status, StatusMaxLength, nameof(status));
        if (string.Equals(next, Status, StringComparison.Ordinal))
        {
            return false;
        }

        Status = next;
        return true;
    }

    /// <summary>
    /// Sets whether the supplier is on the approved vendor list.
    /// </summary>
    /// <param name="approved">Whether the supplier is approved.</param>
    public void SetApprovedVendor(bool approved) => IsApprovedVendor = approved;

    /// <summary>
    /// Locks or unlocks the supplier against changes (done by a workflow).
    /// </summary>
    /// <param name="locked">Whether the supplier is locked.</param>
    public void SetLocked(bool locked) => IsLocked = locked;

    /// <summary>
    /// Puts the supplier on the approved vendor list and activates it (the effect of an approval).
    /// </summary>
    public void Approve()
    {
        Status = SupplierStatuses.Active;
        IsApprovedVendor = true;
        IsLocked = false;
    }

    /// <summary>
    /// Applies the outcome of an evaluation: the rating and the approved vendor flag.
    /// </summary>
    /// <param name="rating">The rating letter.</param>
    /// <param name="approved">Whether the supplier stays on the approved vendor list.</param>
    /// <exception cref="ArgumentOutOfRangeException">The rating is unknown.</exception>
    public void ApplyEvaluation(string rating, bool approved)
    {
        if (!SupplierRatings.IsValid(rating))
        {
            throw new ArgumentOutOfRangeException(nameof(rating), rating, "Unknown rating.");
        }

        Rating = rating;
        IsApprovedVendor = approved;
    }

    /// <summary>Records the outcome of the vendor rating.</summary>
    /// <param name="score">The score from 0 to 100.</param>
    /// <param name="tier">The rating letter.</param>
    public void Rate(decimal score, string tier)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tier);
        RatingScore = score;
        Rating = tier;
    }

    /// <summary>
    /// Sets the qualification status of the supplier.
    /// </summary>
    /// <param name="status">The new status.</param>
    /// <param name="reviewDate">The day the qualification has to be reviewed, or <see langword="null"/>.</param>
    /// <param name="today">Today; it becomes the qualification day when the status lets the supplier order.</param>
    /// <exception cref="ArgumentOutOfRangeException">The status is unknown.</exception>
    public void Qualify(string status, DateOnly? reviewDate, DateOnly today)
    {
        if (!SupplierQualificationStatuses.IsValid(status))
        {
            throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown qualification status.");
        }

        QualificationStatus = status;
        QualifiedAt = SupplierQualificationStatuses.CanOrder(status) ? today : QualifiedAt;
        QualificationReviewDate = reviewDate;
    }

    /// <summary>
    /// Expires the qualification of the supplier (a mandatory qualification document has run out); the qualification day and
    /// the review day are left as they are.
    /// </summary>
    public void ExpireQualification() => QualificationStatus = SupplierQualificationStatuses.Expired;

    /// <summary>
    /// Sets the tolerances of the supplier.
    /// </summary>
    /// <param name="overReceiptTolerancePercent">The over-receipt tolerance, or <see langword="null"/> to use the tenant setting.</param>
    /// <param name="priceTolerancePercent">The invoice price tolerance, or <see langword="null"/> to use the tenant setting.</param>
    public void SetTolerances(decimal? overReceiptTolerancePercent, decimal? priceTolerancePercent)
    {
        OverReceiptTolerancePercent = overReceiptTolerancePercent;
        PriceTolerancePercent = priceTolerancePercent;
    }
}
