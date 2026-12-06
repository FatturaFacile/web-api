// <copyright file="GoodsReceiptItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Purchases.GoodsReceipts;

/// <summary>
/// A goods receipt line as exposed by the API (Laravel "CatalogResource" of a "GoodsReceiptItem": every stored column except
/// "deleted_at", with decimals as fixed-scale strings).
/// </summary>
/// <param name="Id">The line identifier.</param>
/// <param name="GoodsReceiptId">The owning receipt.</param>
/// <param name="PurchaseOrderItemId">The order line the goods were received against.</param>
/// <param name="ProductId">The linked product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity received.</param>
/// <param name="UnitCost">The unit cost.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
public sealed record GoodsReceiptItemDto(
    Guid Id,
    Guid GoodsReceiptId,
    Guid? PurchaseOrderItemId,
    Guid? ProductId,
    string Description,
    [property: FixedScaleDecimal(4)] decimal Quantity,
    [property: FixedScaleDecimal(4)] decimal UnitCost,
    Guid? TenantId,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);
