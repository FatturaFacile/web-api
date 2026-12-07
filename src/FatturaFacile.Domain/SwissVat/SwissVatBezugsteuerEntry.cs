// <copyright file="SwissVatBezugsteuerEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SwissVat;

/// <summary>
/// A reverse-charge (Bezugsteuer) entry (Laravel "SwissVatBezugsteuerEntry", table "swiss_vat_bezugsteuer_entries"): a service
/// bought from a foreign supplier without Swiss VAT, on which the buyer declares the tax. It is detected (or typed in), then
/// confirmed or excluded; a confirmed entry counts in the return and is declared when the return is finalized.
/// </summary>
public sealed class SwissVatBezugsteuerEntry : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of a description and of a reason.
    /// </summary>
    public const int TextMaxLength = 255;

    /// <summary>
    /// The maximum length of the supplier name.
    /// </summary>
    public const int SupplierNameMaxLength = 190;

    /// <summary>
    /// The maximum length of the supplier VAT number.
    /// </summary>
    public const int VatNumberMaxLength = 50;

    /// <summary>
    /// The maximum length of the invoice number.
    /// </summary>
    public const int InvoiceNumberMaxLength = 80;

    /// <summary>
    /// The length of a country code.
    /// </summary>
    public const int CountryLength = 2;

    /// <summary>
    /// The length of a currency code.
    /// </summary>
    public const int CurrencyLength = 3;

    /// <summary>
    /// Initializes a new instance of the <see cref="SwissVatBezugsteuerEntry"/> class, in the "detected" status.
    /// </summary>
    /// <param name="values">The fields of the entry.</param>
    /// <exception cref="ArgumentException">A value is not valid.</exception>
    public SwissVatBezugsteuerEntry(SwissVatBezugsteuerValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        Require(SwissVatVocabulary.IsServiceCategory(values.ServiceCategory), "The service category is not supported.", nameof(values));
        Require(values.SupplierCountry?.Trim().Length == CountryLength, "The supplier country must be a two letter code.", nameof(values));
        Require(!SwissVatVocabulary.IsDomesticCountry(values.SupplierCountry), "A domestic supplier is not subject to the reverse charge.", nameof(values));
        Require(values.Currency?.Trim().Length == CurrencyLength, "The currency must be a three letter code.", nameof(values));
        Require(values.OriginalNetAmount > 0m && values.ExchangeRate > 0m && values.NetAmountChf >= 0m, "The amounts must be positive.", nameof(values));
        Require(values.VatRatePercent is >= 0m and <= 100m, "The VAT rate must be between 0 and 100.", nameof(values));
        SourceDocumentType = CatalogText.Optional(values.SourceDocumentType, 60, nameof(values));
        SourceDocumentId = values.SourceDocumentId;
        SupplierId = values.SupplierId;
        SupplierName = CatalogText.Required(values.SupplierName, SupplierNameMaxLength, nameof(values));
        SupplierCountry = values.SupplierCountry!.Trim().ToUpperInvariant();
        SupplierVatNumber = CatalogText.Optional(values.SupplierVatNumber, VatNumberMaxLength, nameof(values));
        InvoiceNumber = CatalogText.Optional(values.InvoiceNumber, InvoiceNumberMaxLength, nameof(values));
        InvoiceDate = values.InvoiceDate;
        ServiceCategory = values.ServiceCategory;
        Description = CatalogText.Required(values.Description, TextMaxLength, nameof(values));
        Currency = values.Currency!.Trim().ToUpperInvariant();
        OriginalNetAmount = Math.Round(values.OriginalNetAmount, 2, MidpointRounding.AwayFromZero);
        ExchangeRate = Math.Round(values.ExchangeRate, 6, MidpointRounding.AwayFromZero);
        NetAmountChf = Math.Round(values.NetAmountChf, 2, MidpointRounding.AwayFromZero);
        VatRatePercent = Math.Round(values.VatRatePercent, 2, MidpointRounding.AwayFromZero);
        TaxAmountChf = Math.Round(values.TaxAmountChf, 2, MidpointRounding.AwayFromZero);
        DeductibleInputTaxChf = Math.Round(values.DeductibleInputTaxChf, 2, MidpointRounding.AwayFromZero);
        AfcBox = CatalogText.Required(values.AfcBox, 10, nameof(values));
        DetectionSource = CatalogText.Required(values.DetectionSource, 20, nameof(values));
        DetectionReason = CatalogText.Optional(values.DetectionReason, TextMaxLength, nameof(values));
    }

    private SwissVatBezugsteuerEntry()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the return the entry is reported in, or <see langword="null"/> while it is not part of a return.
    /// </summary>
    public Guid? SwissVatReturnId { get; private set; }

    /// <summary>
    /// Gets the type of the document the entry was detected on.
    /// </summary>
    public string? SourceDocumentType { get; }

    /// <summary>
    /// Gets the document the entry was detected on.
    /// </summary>
    public Guid? SourceDocumentId { get; }

    /// <summary>
    /// Gets the supplier contact.
    /// </summary>
    public Guid? SupplierId { get; }

    /// <summary>
    /// Gets the supplier name.
    /// </summary>
    public string SupplierName { get; } = string.Empty;

    /// <summary>
    /// Gets the supplier country.
    /// </summary>
    public string SupplierCountry { get; } = string.Empty;

    /// <summary>
    /// Gets the VAT number of the supplier.
    /// </summary>
    public string? SupplierVatNumber { get; }

    /// <summary>
    /// Gets the number of the invoice.
    /// </summary>
    public string? InvoiceNumber { get; }

    /// <summary>
    /// Gets the date of the invoice.
    /// </summary>
    public DateOnly InvoiceDate { get; }

    /// <summary>
    /// Gets the service category.
    /// </summary>
    public string ServiceCategory { get; } = SwissVatVocabulary.ServiceOther;

    /// <summary>
    /// Gets the description of the service.
    /// </summary>
    public string Description { get; } = string.Empty;

    /// <summary>
    /// Gets the currency of the invoice.
    /// </summary>
    public string Currency { get; } = SwissVatVocabulary.DefaultCurrency;

    /// <summary>
    /// Gets the net amount in the invoice currency.
    /// </summary>
    public decimal OriginalNetAmount { get; }

    /// <summary>
    /// Gets the exchange rate to Swiss francs.
    /// </summary>
    public decimal ExchangeRate { get; } = 1m;

    /// <summary>
    /// Gets the net amount in Swiss francs.
    /// </summary>
    public decimal NetAmountChf { get; }

    /// <summary>
    /// Gets the reverse-charge rate.
    /// </summary>
    public decimal VatRatePercent { get; }

    /// <summary>
    /// Gets the reverse-charge tax in Swiss francs.
    /// </summary>
    public decimal TaxAmountChf { get; }

    /// <summary>
    /// Gets the part of the tax that can be deducted as input tax.
    /// </summary>
    public decimal DeductibleInputTaxChf { get; }

    /// <summary>
    /// Gets the box of the form the tax is reported in.
    /// </summary>
    public string AfcBox { get; } = string.Empty;

    /// <summary>
    /// Gets how the entry was found ("manual" or "auto").
    /// </summary>
    public string DetectionSource { get; } = SwissVatVocabulary.SourceManual;

    /// <summary>
    /// Gets why the entry was found.
    /// </summary>
    public string? DetectionReason { get; }

    /// <summary>
    /// Gets the status ("detected", "confirmed", "excluded" or "declared").
    /// </summary>
    public string Status { get; private set; } = SwissVatVocabulary.BezugsteuerDetected;

    /// <summary>
    /// Gets the user that confirmed the entry.
    /// </summary>
    public Guid? ConfirmedBy { get; private set; }

    /// <summary>
    /// Gets the instant the entry was confirmed.
    /// </summary>
    public DateTime? ConfirmedAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the entry is declared in a finalized return and cannot change any more.
    /// </summary>
    public bool IsDeclared => string.Equals(Status, SwissVatVocabulary.BezugsteuerDeclared, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Confirms the entry, so that it counts in the return.
    /// </summary>
    /// <param name="by">The confirming user, or <see langword="null"/> when unknown.</param>
    /// <param name="at">The instant.</param>
    /// <exception cref="InvalidOperationException">The entry is declared.</exception>
    public void Confirm(Guid? by, DateTime at)
    {
        EnsureOpen();
        Status = SwissVatVocabulary.BezugsteuerConfirmed;
        ConfirmedBy = by;
        ConfirmedAt = at;
    }

    /// <summary>
    /// Excludes the entry from the return.
    /// </summary>
    /// <exception cref="InvalidOperationException">The entry is declared.</exception>
    public void Exclude()
    {
        EnsureOpen();
        Status = SwissVatVocabulary.BezugsteuerExcluded;
        ConfirmedBy = null;
        ConfirmedAt = null;
    }

    /// <summary>
    /// Reports the entry in a return, or takes it out of one.
    /// </summary>
    /// <param name="returnId">The return, or <see langword="null"/> to release the entry.</param>
    public void AttachToReturn(Guid? returnId) => SwissVatReturnId = returnId;

    /// <summary>
    /// Marks the entry as declared: the return it belongs to was finalized.
    /// </summary>
    public void MarkDeclared() => Status = SwissVatVocabulary.BezugsteuerDeclared;

    private static void Require(bool valid, string message, string parameterName)
    {
        if (!valid)
        {
            throw new ArgumentException(message, parameterName);
        }
    }

    private void EnsureOpen()
    {
        if (IsDeclared)
        {
            throw new InvalidOperationException("A declared entry cannot be changed.");
        }
    }
}
