// <copyright file="DropshipmentPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Maps the dropshipments and their virtual stock movements to the API resources.
/// </summary>
public static class DropshipmentPresenter
{
    /// <summary>
    /// Maps a dropshipment.
    /// </summary>
    /// <param name="dropship">The dropshipment.</param>
    /// <param name="movements">The virtual stock movements, or <see langword="null"/> when they are not loaded.</param>
    /// <returns>The resource.</returns>
    public static DropshipmentDto Map(PurchaseOrderDropship dropship, IReadOnlyList<PurchaseOrderVirtualStockMovement>? movements = null)
    {
        ArgumentNullException.ThrowIfNull(dropship);
        return new DropshipmentDto(
            dropship.Id,
            dropship.PurchaseOrderId,
            dropship.SalesOrderId,
            dropship.Status,
            dropship.RecipientName,
            dropship.RecipientStreet,
            dropship.RecipientHouseNumber,
            dropship.RecipientPostalCode,
            dropship.RecipientCity,
            dropship.RecipientRegion,
            dropship.RecipientCountryCode,
            dropship.RecipientPhone,
            dropship.RecipientEmail,
            dropship.DeliveryNotes,
            dropship.DdtNumber,
            string.IsNullOrWhiteSpace(dropship.DdtPayload) ? null : JsonElement.Parse(dropship.DdtPayload),
            dropship.SupplierShipmentReference,
            dropship.DeliveryProofReference,
            dropship.BillingAuthorized,
            dropship.BillingAuthorizationReference,
            dropship.VatScheme,
            dropship.VatSchemeSource,
            dropship.VatBuyerCountry,
            dropship.VatSupplierCountry,
            dropship.VatCustomerCountry,
            dropship.VatReverseChargePurchase,
            dropship.VatReverseChargeSale,
            dropship.VatImport,
            dropship.VatZeroRatedSale,
            dropship.VatRequiresForeignRegistration,
            string.IsNullOrWhiteSpace(dropship.VatAnnotationKeys) ? [] : JsonSerializer.Deserialize<List<string>>(dropship.VatAnnotationKeys) ?? [],
            dropship.VatLegalReference,
            dropship.IntrastatRequired,
            dropship.IntrastatFlow,
            dropship.VatOverrideReason,
            dropship.VatOverriddenAt,
            dropship.DdtIssuedAt,
            dropship.DeliveredAt,
            dropship.BillingAuthorizedAt,
            movements?.Select(MapMovement).ToList());
    }

    /// <summary>
    /// Maps a virtual stock movement.
    /// </summary>
    /// <param name="movement">The movement.</param>
    /// <returns>The resource.</returns>
    public static DropshipMovementDto MapMovement(PurchaseOrderVirtualStockMovement movement)
    {
        ArgumentNullException.ThrowIfNull(movement);
        return new DropshipMovementDto(
            movement.PurchaseOrderLineId,
            movement.Direction,
            ProcurementDecimal.Text(movement.QuantityBase, 4),
            movement.BaseUom,
            ProcurementDecimal.Text(movement.UnitCostBase, 6),
            ProcurementDecimal.Text(movement.ValuedAmount, 2),
            movement.MovedAt);
    }
}
