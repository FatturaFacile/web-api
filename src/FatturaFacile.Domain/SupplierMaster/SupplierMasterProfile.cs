// <copyright file="SupplierMasterProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierMaster;

/// <summary>The Swiss and Italian master data of a supplier ("supplier_master_profiles").</summary>
public sealed class SupplierMasterProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the country (CH or IT).</summary>
    public string CountryCode { get; set; } = "IT";

    /// <summary>Gets or sets the legal name.</summary>
    public string LegalName { get; set; } = string.Empty;

    /// <summary>Gets or sets the trade name.</summary>
    public string? TradeName { get; set; }

    /// <summary>Gets or sets the supplier type.</summary>
    public string SupplierType { get; set; } = "goods";

    /// <summary>Gets or sets the default payment method.</summary>
    public string? DefaultPaymentMethod { get; set; }

    /// <summary>Gets or sets the minimum order value.</summary>
    public decimal? MinimumOrderValue { get; set; }

    /// <summary>Gets or sets the lead time in days.</summary>
    public int? LeadTimeDays { get; set; }

    /// <summary>Gets or sets the framework contract.</summary>
    public Guid? FrameworkContractId { get; set; }

    /// <summary>Gets or sets the price list.</summary>
    public Guid? PriceListId { get; set; }

    /// <summary>Gets or sets the Swiss enterprise number.</summary>
    public string? UidNumber { get; set; }

    /// <summary>Gets or sets the VAT register suffix of the UID.</summary>
    public string? UidVatSuffix { get; set; }

    /// <summary>Gets or sets a value indicating whether the supplier is liable to Swiss VAT.</summary>
    public bool ChVatLiable { get; set; }

    /// <summary>Gets or sets the Swiss VAT rate.</summary>
    public decimal? ChVatRate { get; set; }

    /// <summary>Gets or sets the AVS status.</summary>
    public string? AvsStatus { get; set; }

    /// <summary>Gets or sets the SUVA number.</summary>
    public string? SuvaNumber { get; set; }

    /// <summary>Gets or sets the SUVA status.</summary>
    public string? SuvaStatus { get; set; }

    /// <summary>Gets or sets the legal form.</summary>
    public string? LegalForm { get; set; }

    /// <summary>Gets or sets the legal seat.</summary>
    public string? LegalSeat { get; set; }

    /// <summary>Gets or sets the IBAN.</summary>
    public string? Iban { get; set; }

    /// <summary>Gets or sets a value indicating whether the IBAN is a QR-IBAN.</summary>
    public bool IsQrIban { get; set; }

    /// <summary>Gets or sets the QR reference type.</summary>
    public string? QrReferenceType { get; set; }

    /// <summary>Gets or sets the BIC.</summary>
    public string? Bic { get; set; }

    /// <summary>Gets or sets the clearing number.</summary>
    public string? ClearingNumber { get; set; }

    /// <summary>Gets or sets the Italian VAT number.</summary>
    public string? PartitaIva { get; set; }

    /// <summary>Gets or sets the Italian tax code.</summary>
    public string? CodiceFiscale { get; set; }

    /// <summary>Gets or sets the SDI recipient code.</summary>
    public string? SdiCode { get; set; }

    /// <summary>Gets or sets the certified mail address.</summary>
    public string? PecEmail { get; set; }

    /// <summary>Gets or sets the Italian tax regime.</summary>
    public string? RegimeFiscale { get; set; }

    /// <summary>Gets or sets a value indicating whether split payment applies.</summary>
    public bool SplitPayment { get; set; }

    /// <summary>Gets or sets a value indicating whether withholding tax applies.</summary>
    public bool WithholdingEnabled { get; set; }

    /// <summary>Gets or sets the withholding rate.</summary>
    public decimal? WithholdingRate { get; set; }

    /// <summary>Gets or sets the share of the amount subject to withholding.</summary>
    public decimal? WithholdingTaxableBasePercent { get; set; }

    /// <summary>Gets or sets the withholding reason code.</summary>
    public string? WithholdingReasonCode { get; set; }

    /// <summary>Gets or sets a value indicating whether a pension fund contribution applies.</summary>
    public bool PensionFundEnabled { get; set; }

    /// <summary>Gets or sets the pension fund type.</summary>
    public string? PensionFundType { get; set; }

    /// <summary>Gets or sets the pension fund rate.</summary>
    public decimal? PensionFundRate { get; set; }

    /// <summary>Gets or sets a value indicating whether virtual stamp duty applies.</summary>
    public bool VirtualStampDuty { get; set; }

    /// <summary>Gets or sets when Zefix confirmed the company.</summary>
    public DateTime? ZefixVerifiedAt { get; set; }

    /// <summary>Gets or sets when VIES confirmed the VAT number.</summary>
    public DateTime? ViesVerifiedAt { get; set; }

    /// <summary>Gets or sets the last lookup answers as JSON.</summary>
    public string? LookupPayload { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
