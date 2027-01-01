// <copyright file="SupplierProfileInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The body of the master data form (PUT replaces the fields; omitted lists and flags are kept).</summary>
public sealed record SupplierProfileInput
{
    /// <summary>Gets the country (CH or IT).</summary>
    public string? CountryCode { get; init; }

    /// <summary>Gets the legal name.</summary>
    public string? LegalName { get; init; }

    /// <summary>Gets the trade name.</summary>
    public string? TradeName { get; init; }

    /// <summary>Gets the supplier type.</summary>
    public string? SupplierType { get; init; }

    /// <summary>Gets the form status.</summary>
    public string? QualificationStatus { get; init; }

    /// <summary>Gets the review day.</summary>
    public DateOnly? QualificationReviewDate { get; init; }

    /// <summary>Gets the qualification notes.</summary>
    public string? QualificationNotes { get; init; }

    /// <summary>Gets the currency.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the payment terms.</summary>
    public string? PaymentTermsCode { get; init; }

    /// <summary>Gets the incoterm.</summary>
    public string? Incoterms { get; init; }

    /// <summary>Gets the payment method.</summary>
    public string? DefaultPaymentMethod { get; init; }

    /// <summary>Gets the minimum order value.</summary>
    public decimal? MinimumOrderValue { get; init; }

    /// <summary>Gets the lead time.</summary>
    public int? LeadTimeDays { get; init; }

    /// <summary>Gets the framework contract.</summary>
    public Guid? FrameworkContractId { get; init; }

    /// <summary>Gets the price list.</summary>
    public Guid? PriceListId { get; init; }

    /// <summary>Gets the UID.</summary>
    public string? UidNumber { get; init; }

    /// <summary>Gets whether liable to Swiss VAT.</summary>
    public bool? ChVatLiable { get; init; }

    /// <summary>Gets the Swiss VAT rate.</summary>
    public decimal? ChVatRate { get; init; }

    /// <summary>Gets the AVS status.</summary>
    public string? AvsStatus { get; init; }

    /// <summary>Gets the SUVA number.</summary>
    public string? SuvaNumber { get; init; }

    /// <summary>Gets the SUVA status.</summary>
    public string? SuvaStatus { get; init; }

    /// <summary>Gets the legal form.</summary>
    public string? LegalForm { get; init; }

    /// <summary>Gets the legal seat.</summary>
    public string? LegalSeat { get; init; }

    /// <summary>Gets the IBAN.</summary>
    public string? Iban { get; init; }

    /// <summary>Gets the QR reference type.</summary>
    public string? QrReferenceType { get; init; }

    /// <summary>Gets the BIC.</summary>
    public string? Bic { get; init; }

    /// <summary>Gets the clearing number.</summary>
    public string? ClearingNumber { get; init; }

    /// <summary>Gets the partita IVA.</summary>
    public string? PartitaIva { get; init; }

    /// <summary>Gets the codice fiscale.</summary>
    public string? CodiceFiscale { get; init; }

    /// <summary>Gets the SDI code.</summary>
    public string? SdiCode { get; init; }

    /// <summary>Gets the PEC address.</summary>
    public string? PecEmail { get; init; }

    /// <summary>Gets the tax regime.</summary>
    public string? RegimeFiscale { get; init; }

    /// <summary>Gets whether split payment applies.</summary>
    public bool? SplitPayment { get; init; }

    /// <summary>Gets whether withholding applies.</summary>
    public bool? WithholdingEnabled { get; init; }

    /// <summary>Gets the withholding rate.</summary>
    public decimal? WithholdingRate { get; init; }

    /// <summary>Gets the taxable share.</summary>
    public decimal? WithholdingTaxableBasePercent { get; init; }

    /// <summary>Gets the withholding reason.</summary>
    public string? WithholdingReasonCode { get; init; }

    /// <summary>Gets whether a pension contribution applies.</summary>
    public bool? PensionFundEnabled { get; init; }

    /// <summary>Gets the pension fund type.</summary>
    public string? PensionFundType { get; init; }

    /// <summary>Gets the pension fund rate.</summary>
    public decimal? PensionFundRate { get; init; }

    /// <summary>Gets whether virtual stamp duty applies.</summary>
    public bool? VirtualStampDuty { get; init; }

    /// <summary>Gets the addresses; omitted keeps them.</summary>
    public IReadOnlyList<ProfileAddressInput>? Addresses { get; init; }

    /// <summary>Gets the contacts; omitted keeps them.</summary>
    public IReadOnlyList<ProfileContactInput>? Contacts { get; init; }
}
