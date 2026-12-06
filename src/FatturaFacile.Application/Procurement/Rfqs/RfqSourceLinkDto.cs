// <copyright file="RfqSourceLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// A requisition line converted into an RFQ (an element of "source_requisition_links").
/// </summary>
/// <param name="Id">The link identifier.</param>
/// <param name="PurchaseRequisitionId">The requisition.</param>
/// <param name="PurchaseRequisitionLineId">The requisition line.</param>
/// <param name="RequisitionNumber">The requisition number.</param>
/// <param name="TargetDocumentLineId">The RFQ line.</param>
/// <param name="ConvertedQuantity">The converted quantity.</param>
public sealed record RfqSourceLinkDto(Guid Id, Guid PurchaseRequisitionId, Guid PurchaseRequisitionLineId, string? RequisitionNumber, Guid? TargetDocumentLineId, string ConvertedQuantity);
