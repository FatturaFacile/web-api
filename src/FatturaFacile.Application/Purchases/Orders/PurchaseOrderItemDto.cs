// <copyright file="PurchaseOrderItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Purchases.Orders;

/// <summary>
/// A purchase order line as exposed by the API (Laravel "CatalogResource" of a "PurchaseOrderItem": every stored column
/// except "deleted_at", with decimals as fixed-scale strings).
/// </summary>
/// <param name="Id">The line identifier.</param>
/// <param name="PurchaseOrderId">The owning order.</param>
/// <param name="ProductId">The linked product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The ordered quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="TaxRate">The VAT rate percentage.</param>
/// <param name="LineTotal">The taxable line total.</param>
/// <param name="QuantityReceived">The quantity received so far.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
public sealed record PurchaseOrderItemDto(
    Guid Id,
    Guid PurchaseOrderId,
    Guid? ProductId,
    string Description,
    [property: FixedScaleDecimal(4)] decimal Quantity,
    [property: FixedScaleDecimal(4)] decimal UnitPrice,
    [property: FixedScaleDecimal(2)] decimal TaxRate,
    [property: FixedScaleDecimal(2)] decimal LineTotal,
    [property: FixedScaleDecimal(4)] decimal QuantityReceived,
    Guid? TenantId,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);
