// <copyright file="PurchaseOrderSourceLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// A requisition line converted into the purchase order ("source_requisition_links" of the order resource).
/// </summary>
/// <param name="Id">The link.</param>
/// <param name="PurchaseRequisitionId">The requisition.</param>
/// <param name="PurchaseRequisitionLineId">The requisition line.</param>
/// <param name="RequisitionNumber">The number of the requisition.</param>
/// <param name="TargetDocumentLineId">The order line the quantity went to.</param>
/// <param name="ConvertedQuantity">The converted quantity (four decimals).</param>
public sealed record PurchaseOrderSourceLinkDto(
    Guid Id,
    Guid PurchaseRequisitionId,
    Guid PurchaseRequisitionLineId,
    string? RequisitionNumber,
    Guid? TargetDocumentLineId,
    string ConvertedQuantity);
