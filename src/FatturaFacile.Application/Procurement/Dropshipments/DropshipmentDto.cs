// <copyright file="DropshipmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// A dropshipment as the API returns it (Laravel "PurchaseOrderDropshipResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="PurchaseOrderId">The supplier order.</param>
/// <param name="SalesOrderId">The dropship sales order.</param>
/// <param name="Status">The status.</param>
/// <param name="RecipientName">The name of the final recipient.</param>
/// <param name="RecipientStreet">The street.</param>
/// <param name="RecipientHouseNumber">The house number.</param>
/// <param name="RecipientPostalCode">The postal code.</param>
/// <param name="RecipientCity">The city.</param>
/// <param name="RecipientRegion">The region.</param>
/// <param name="RecipientCountryCode">The ISO country code.</param>
/// <param name="RecipientPhone">The phone.</param>
/// <param name="RecipientEmail">The e-mail address.</param>
/// <param name="DeliveryNotes">The delivery notes.</param>
/// <param name="DdtNumber">The number of the transport document.</param>
/// <param name="DdtPayload">The content of the transport document.</param>
/// <param name="SupplierShipmentReference">The shipment reference of the supplier.</param>
/// <param name="DeliveryProofReference">The reference of the proof of delivery.</param>
/// <param name="BillingAuthorized">Whether the invoicing of the customer is authorized.</param>
/// <param name="BillingAuthorizationReference">The reference of the authorization.</param>
/// <param name="VatScheme">The VAT scheme.</param>
/// <param name="VatSchemeSource">Who chose the scheme: auto or manual.</param>
/// <param name="VatBuyerCountry">The country of our company.</param>
/// <param name="VatSupplierCountry">The country of the supplier.</param>
/// <param name="VatCustomerCountry">The country of the customer.</param>
/// <param name="VatReverseChargePurchase">Whether the purchase is under reverse charge.</param>
/// <param name="VatReverseChargeSale">Whether the sale is under reverse charge.</param>
/// <param name="VatImport">Whether import VAT is due.</param>
/// <param name="VatZeroRatedSale">Whether the sale is zero rated.</param>
/// <param name="VatRequiresForeignRegistration">Whether a foreign registration is required.</param>
/// <param name="VatAnnotationKeys">The translation keys of the invoice annotations.</param>
/// <param name="VatLegalReference">The legal reference.</param>
/// <param name="IntrastatRequired">Whether an Intrastat declaration is required.</param>
/// <param name="IntrastatFlow">The Intrastat flow.</param>
/// <param name="VatOverrideReason">The reason of the manual scheme.</param>
/// <param name="VatOverriddenAt">The moment the scheme was forced.</param>
/// <param name="DdtIssuedAt">The moment the transport document was issued.</param>
/// <param name="DeliveredAt">The moment of the delivery notice.</param>
/// <param name="BillingAuthorizedAt">The moment the invoicing was authorized.</param>
/// <param name="VirtualStockMovements">The bookings of the virtual warehouse; absent when not loaded.</param>
public sealed record DropshipmentDto(
    Guid Id,
    Guid PurchaseOrderId,
    Guid? SalesOrderId,
    string Status,
    string RecipientName,
    string RecipientStreet,
    string? RecipientHouseNumber,
    string RecipientPostalCode,
    string RecipientCity,
    string? RecipientRegion,
    string RecipientCountryCode,
    string? RecipientPhone,
    string? RecipientEmail,
    string? DeliveryNotes,
    string? DdtNumber,
    JsonElement? DdtPayload,
    string? SupplierShipmentReference,
    string? DeliveryProofReference,
    bool BillingAuthorized,
    string? BillingAuthorizationReference,
    string? VatScheme,
    string VatSchemeSource,
    string? VatBuyerCountry,
    string? VatSupplierCountry,
    string? VatCustomerCountry,
    bool VatReverseChargePurchase,
    bool VatReverseChargeSale,
    bool VatImport,
    bool VatZeroRatedSale,
    bool VatRequiresForeignRegistration,
    IReadOnlyList<string> VatAnnotationKeys,
    string? VatLegalReference,
    bool IntrastatRequired,
    string? IntrastatFlow,
    string? VatOverrideReason,
    DateTime? VatOverriddenAt,
    DateTime? DdtIssuedAt,
    DateTime? DeliveredAt,
    DateTime? BillingAuthorizedAt,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<DropshipMovementDto>? VirtualStockMovements = null);
