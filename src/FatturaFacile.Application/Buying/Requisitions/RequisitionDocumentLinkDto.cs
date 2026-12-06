// <copyright file="RequisitionDocumentLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The link between a requisition line and the document created from it.
/// </summary>
/// <param name="Id">The link identifier.</param>
/// <param name="PurchaseRequisitionId">The requisition.</param>
/// <param name="PurchaseRequisitionLineId">The requisition line.</param>
/// <param name="TargetDocumentType">The target type.</param>
/// <param name="TargetDocumentId">The target document.</param>
/// <param name="TargetDocumentNumber">The target number.</param>
/// <param name="TargetDocumentLineId">The target line.</param>
/// <param name="ConvertedQuantity">The converted quantity.</param>
/// <param name="CreatedByUserId">The converting user.</param>
/// <param name="CreatedAt">The creation instant.</param>
public sealed record RequisitionDocumentLinkDto(
    Guid Id,
    Guid PurchaseRequisitionId,
    Guid PurchaseRequisitionLineId,
    string TargetDocumentType,
    Guid TargetDocumentId,
    string TargetDocumentNumber,
    Guid? TargetDocumentLineId,
    decimal ConvertedQuantity,
    Guid? CreatedByUserId,
    DateTime? CreatedAt);
