// <copyright file="GoodsReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Purchases.GoodsReceipts;

/// <summary>
/// A goods receipt as exposed by the API (Laravel "CatalogResource" of a "GoodsReceipt": every stored column except
/// "deleted_at"), with the lines when they are loaded.
/// </summary>
/// <param name="Id">The receipt identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="SupplierId">The supplier contact.</param>
/// <param name="PurchaseOrderId">The purchase order the goods were received against.</param>
/// <param name="ReceiptNumber">The number taken from the receipt series.</param>
/// <param name="Date">The receipt date.</param>
/// <param name="Notes">The notes.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="Items">The lines, omitted when they are not loaded.</param>
public sealed record GoodsReceiptDto(
    Guid Id,
    Guid? TenantId,
    Guid SupplierId,
    Guid? PurchaseOrderId,
    string ReceiptNumber,
    DateOnly Date,
    string? Notes,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<GoodsReceiptItemDto>? Items = null);
