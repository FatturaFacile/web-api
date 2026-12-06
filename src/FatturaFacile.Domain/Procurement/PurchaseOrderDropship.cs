// <copyright file="PurchaseOrderDropship.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// A dropshipment of the procurement module (table "purchase_order_dropships"): the supplier of a purchase order ships the
/// goods of a dropship sales order straight to the customer. It carries the delivery address, the custom transport document
/// (DDT), the delivery notice, the authorization to invoice the customer and the VAT treatment.
/// </summary>
/// <param name="purchaseOrderId">The supplier order.</param>
/// <param name="salesOrderId">The dropship sales order.</param>
/// <param name="recipientName">The name of the final recipient.</param>
/// <param name="recipientStreet">The street of the final recipient.</param>
/// <param name="recipientPostalCode">The postal code of the final recipient.</param>
/// <param name="recipientCity">The city of the final recipient.</param>
/// <param name="recipientCountryCode">The ISO country code of the final recipient.</param>
public sealed class PurchaseOrderDropship(
    Guid purchaseOrderId,
    Guid? salesOrderId,
    string recipientName,
    string recipientStreet,
    string recipientPostalCode,
    string recipientCity,
    string recipientCountryCode)
    : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// The maximum length of the short text columns of the recipient.
    /// </summary>
    public const int RecipientMaxLength = 190;

    /// <summary>
    /// The maximum length of a reference column.
    /// </summary>
    public const int ReferenceMaxLength = 190;

    /// <summary>
    /// The maximum length of the legal reference of the VAT scheme.
    /// </summary>
    public const int LegalReferenceMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the supplier order.
    /// </summary>
    public Guid PurchaseOrderId { get; } = purchaseOrderId;

    /// <summary>
    /// Gets the dropship sales order.
    /// </summary>
    public Guid? SalesOrderId { get; } = salesOrderId;

    /// <summary>
    /// Gets the status (see <see cref="DropshipStatuses"/>).
    /// </summary>
    public string Status { get; private set; } = DropshipStatuses.Pending;

    /// <summary>
    /// Gets the name of the final recipient.
    /// </summary>
    public string RecipientName { get; } = CatalogText.Required(recipientName, RecipientMaxLength, nameof(recipientName));

    /// <summary>
    /// Gets the street of the final recipient.
    /// </summary>
    public string RecipientStreet { get; } = CatalogText.Required(recipientStreet, RecipientMaxLength, nameof(recipientStreet));

    /// <summary>
    /// Gets the house number of the final recipient.
    /// </summary>
    public string? RecipientHouseNumber { get; private set; }

    /// <summary>
    /// Gets the postal code of the final recipient.
    /// </summary>
    public string RecipientPostalCode { get; } = CatalogText.Required(recipientPostalCode, 20, nameof(recipientPostalCode));

    /// <summary>
    /// Gets the city of the final recipient.
    /// </summary>
    public string RecipientCity { get; } = CatalogText.Required(recipientCity, 120, nameof(recipientCity));

    /// <summary>
    /// Gets the region of the final recipient.
    /// </summary>
    public string? RecipientRegion { get; private set; }

    /// <summary>
    /// Gets the ISO country code of the final recipient.
    /// </summary>
    public string RecipientCountryCode { get; } = CatalogText.Required(recipientCountryCode, 2, nameof(recipientCountryCode)).ToUpperInvariant();

    /// <summary>
    /// Gets the phone of the final recipient.
    /// </summary>
    public string? RecipientPhone { get; private set; }

    /// <summary>
    /// Gets the e-mail address of the final recipient.
    /// </summary>
    public string? RecipientEmail { get; private set; }

    /// <summary>
    /// Gets the delivery notes.
    /// </summary>
    public string? DeliveryNotes { get; private set; }

    /// <summary>
    /// Gets the number of the custom transport document.
    /// </summary>
    public string? DdtNumber { get; private set; }

    /// <summary>
    /// Gets the moment the transport document was issued.
    /// </summary>
    public DateTime? DdtIssuedAt { get; private set; }

    /// <summary>
    /// Gets the content of the transport document as JSON.
    /// </summary>
    public string? DdtPayload { get; private set; }

    /// <summary>
    /// Gets the reference of the shipment of the supplier.
    /// </summary>
    public string? SupplierShipmentReference { get; private set; }

    /// <summary>
    /// Gets the reference of the proof of delivery.
    /// </summary>
    public string? DeliveryProofReference { get; private set; }

    /// <summary>
    /// Gets the moment of the delivery notice.
    /// </summary>
    public DateTime? DeliveredAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the active invoicing of the customer is authorized.
    /// </summary>
    public bool BillingAuthorized { get; private set; }

    /// <summary>
    /// Gets the moment the invoicing was first authorized.
    /// </summary>
    public DateTime? BillingAuthorizedAt { get; private set; }

    /// <summary>
    /// Gets the reference of the authorization to invoice.
    /// </summary>
    public string? BillingAuthorizationReference { get; private set; }

    /// <summary>
    /// Gets the VAT scheme (see <see cref="DropshipVatSchemes"/>).
    /// </summary>
    public string? VatScheme { get; private set; }

    /// <summary>
    /// Gets who chose the VAT scheme: "auto" or "manual".
    /// </summary>
    public string VatSchemeSource { get; private set; } = DropshipVatSchemes.SourceAuto;

    /// <summary>
    /// Gets the country of our company.
    /// </summary>
    public string? VatBuyerCountry { get; private set; }

    /// <summary>
    /// Gets the country of the supplier.
    /// </summary>
    public string? VatSupplierCountry { get; private set; }

    /// <summary>
    /// Gets the country of the customer.
    /// </summary>
    public string? VatCustomerCountry { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the purchase is under reverse charge.
    /// </summary>
    public bool VatReverseChargePurchase { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the sale is under reverse charge.
    /// </summary>
    public bool VatReverseChargeSale { get; private set; }

    /// <summary>
    /// Gets a value indicating whether import VAT is due.
    /// </summary>
    public bool VatImport { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the sale is zero rated.
    /// </summary>
    public bool VatZeroRatedSale { get; private set; }

    /// <summary>
    /// Gets a value indicating whether a foreign VAT registration is required.
    /// </summary>
    public bool VatRequiresForeignRegistration { get; private set; }

    /// <summary>
    /// Gets the translation keys of the invoice annotations as JSON.
    /// </summary>
    public string? VatAnnotationKeys { get; private set; }

    /// <summary>
    /// Gets the legal reference of the VAT scheme.
    /// </summary>
    public string? VatLegalReference { get; private set; }

    /// <summary>
    /// Gets a value indicating whether an Intrastat declaration is required.
    /// </summary>
    public bool IntrastatRequired { get; private set; }

    /// <summary>
    /// Gets the Intrastat flow.
    /// </summary>
    public string? IntrastatFlow { get; private set; }

    /// <summary>
    /// Gets the reason of the manual VAT scheme.
    /// </summary>
    public string? VatOverrideReason { get; private set; }

    /// <summary>
    /// Gets the user who forced the VAT scheme.
    /// </summary>
    public Guid? VatOverriddenBy { get; private set; }

    /// <summary>
    /// Gets the moment the VAT scheme was forced.
    /// </summary>
    public DateTime? VatOverriddenAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Stores the optional parts of the delivery address.
    /// </summary>
    /// <param name="houseNumber">The house number, or <see langword="null"/>.</param>
    /// <param name="region">The region, or <see langword="null"/>.</param>
    /// <param name="phone">The phone, or <see langword="null"/>.</param>
    /// <param name="email">The e-mail address, or <see langword="null"/>.</param>
    /// <param name="deliveryNotes">The delivery notes, or <see langword="null"/>.</param>
    public void DescribeRecipient(string? houseNumber, string? region, string? phone, string? email, string? deliveryNotes)
    {
        RecipientHouseNumber = CatalogText.Optional(houseNumber, 20, nameof(houseNumber));
        RecipientRegion = CatalogText.Optional(region, 60, nameof(region));
        RecipientPhone = CatalogText.Optional(phone, 40, nameof(phone));
        RecipientEmail = CatalogText.Optional(email, RecipientMaxLength, nameof(email));
        DeliveryNotes = CatalogText.Optional(deliveryNotes, 1000, nameof(deliveryNotes));
    }

    /// <summary>
    /// Applies a VAT resolution and the source that chose it. An automatic resolution discards a manual override.
    /// </summary>
    /// <param name="resolution">The resolution.</param>
    /// <param name="source">The source ("auto" or "manual").</param>
    public void ApplyVat(DropshipVatResolution resolution, string source)
    {
        ArgumentNullException.ThrowIfNull(resolution);
        VatScheme = resolution.Scheme;
        VatSchemeSource = source;
        VatBuyerCountry = resolution.BuyerCountry;
        VatSupplierCountry = resolution.SupplierCountry;
        VatCustomerCountry = resolution.CustomerCountry;
        VatReverseChargePurchase = resolution.ReverseChargePurchase;
        VatReverseChargeSale = resolution.ReverseChargeSale;
        VatImport = resolution.ImportVat;
        VatZeroRatedSale = resolution.ZeroRatedSale;
        VatRequiresForeignRegistration = resolution.RequiresForeignRegistration;
        VatAnnotationKeys = JsonSerializer.Serialize(resolution.AnnotationKeys);
        VatLegalReference = resolution.LegalReference;
        IntrastatRequired = resolution.IntrastatRequired;
        IntrastatFlow = resolution.IntrastatFlow;
        if (string.Equals(source, DropshipVatSchemes.SourceAuto, StringComparison.Ordinal))
        {
            VatOverrideReason = null;
            VatOverriddenBy = null;
            VatOverriddenAt = null;
        }
    }

    /// <summary>
    /// Records that an accountant forced the VAT scheme.
    /// </summary>
    /// <param name="reason">The reason.</param>
    /// <param name="user">The accountant.</param>
    /// <param name="at">The moment.</param>
    public void RecordVatOverride(string reason, Guid? user, DateTime at)
    {
        VatOverrideReason = CatalogText.Required(reason, 500, nameof(reason));
        VatOverriddenBy = user;
        VatOverriddenAt = at;
    }

    /// <summary>
    /// Stores the issued transport document: the dropshipment moves from pending to DDT issued.
    /// </summary>
    /// <param name="number">The number of the document.</param>
    /// <param name="issuedAt">The moment of issue.</param>
    /// <param name="payload">The content of the document as JSON.</param>
    public void IssueDdt(string number, DateTime issuedAt, string payload)
    {
        DdtNumber = CatalogText.Required(number, ReferenceMaxLength, nameof(number));
        DdtIssuedAt = issuedAt;
        DdtPayload = payload;
        if (string.Equals(Status, DropshipStatuses.Pending, StringComparison.Ordinal))
        {
            Status = DropshipStatuses.DdtIssued;
        }
    }

    /// <summary>
    /// Records the delivery notice of the supplier and authorizes the invoicing of the customer.
    /// </summary>
    /// <param name="complete">Whether every line of the order is delivered.</param>
    /// <param name="deliveredAt">The moment of the delivery.</param>
    /// <param name="deliveryProofReference">The proof of delivery, or <see langword="null"/> to keep the stored one.</param>
    /// <param name="supplierShipmentReference">The shipment reference, or <see langword="null"/> to keep the stored one.</param>
    /// <param name="authorizedAt">The moment of the authorization (kept when the invoicing was authorized before).</param>
    /// <param name="defaultReference">The authorization reference used when none exists yet.</param>
    public void RecordDelivery(bool complete, DateTime deliveredAt, string? deliveryProofReference, string? supplierShipmentReference, DateTime authorizedAt, string defaultReference)
    {
        Status = complete ? DropshipStatuses.Delivered : DropshipStatuses.PartiallyDelivered;
        DeliveredAt = deliveredAt;
        DeliveryProofReference = CatalogText.Optional(deliveryProofReference, ReferenceMaxLength, nameof(deliveryProofReference)) ?? DeliveryProofReference;
        SupplierShipmentReference = CatalogText.Optional(supplierShipmentReference, 120, nameof(supplierShipmentReference)) ?? SupplierShipmentReference;
        BillingAuthorized = true;
        BillingAuthorizedAt ??= authorizedAt;
        BillingAuthorizationReference ??= defaultReference;
    }
}
