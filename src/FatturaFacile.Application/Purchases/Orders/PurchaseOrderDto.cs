// <copyright file="PurchaseOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Purchases.Orders;

/// <summary>
/// A purchase order as exposed by the API (Laravel "CatalogResource" of a "PurchaseOrder": the stored columns of this API
/// except "deleted_at", with decimals as fixed-scale strings), plus the supplier summary and, when loaded, the lines.
/// </summary>
/// <param name="Id">The order identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="SupplierId">The supplier contact.</param>
/// <param name="PurchaseRequestId">The internal purchase request the order was raised from.</param>
/// <param name="OrderNumber">The number taken from the order series.</param>
/// <param name="Date">The document date.</param>
/// <param name="DeliveryDueDate">The delivery due date.</param>
/// <param name="Status">The workflow status.</param>
/// <param name="Currency">The ISO 4217 currency.</param>
/// <param name="TotalNet">The net total.</param>
/// <param name="TotalTax">The total VAT.</param>
/// <param name="TotalGross">The grand total.</param>
/// <param name="NetAmount">The net amount the procurement module reads.</param>
/// <param name="TaxAmount">The tax amount the procurement module reads.</param>
/// <param name="TotalAmount">The total amount the procurement module reads.</param>
/// <param name="OrderType">The order type of the procurement module.</param>
/// <param name="ExchangeRate">The exchange rate to the accounting currency.</param>
/// <param name="Notes">The notes.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="Supplier">The supplier summary, omitted when it is not visible.</param>
/// <param name="Items">The lines, omitted when they are not loaded.</param>
public sealed record PurchaseOrderDto(
    Guid Id,
    Guid? TenantId,
    Guid SupplierId,
    Guid? PurchaseRequestId,
    string OrderNumber,
    DateOnly Date,
    DateOnly? DeliveryDueDate,
    string Status,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal TotalNet,
    [property: FixedScaleDecimal(2)] decimal TotalTax,
    [property: FixedScaleDecimal(2)] decimal TotalGross,
    [property: FixedScaleDecimal(2)] decimal NetAmount,
    [property: FixedScaleDecimal(2)] decimal TaxAmount,
    [property: FixedScaleDecimal(2)] decimal TotalAmount,
    string OrderType,
    [property: FixedScaleDecimal(6)] decimal ExchangeRate,
    string? Notes,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] PurchaseSupplierDto? Supplier = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<PurchaseOrderItemDto>? Items = null);
