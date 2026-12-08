// <copyright file="RequisitionDocumentLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Buying.Requisitions;

/// <summary>
/// The link between a requisition line and the RFQ or purchase order created from it.
/// </summary>
public sealed class RequisitionDocumentLink : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The target type of an RFQ.</summary>
    public const string RfqTarget = "rfq_mod_045";

    /// <summary>The target type of a purchase order.</summary>
    public const string OrderTarget = "po_mod_046";

    /// <summary>
    /// Initializes a new instance of the <see cref="RequisitionDocumentLink"/> class.
    /// </summary>
    /// <param name="requisitionId">The requisition.</param>
    /// <param name="lineId">The requisition line.</param>
    /// <param name="targetType">The target type: "rfq_mod_045" or "po_mod_046".</param>
    /// <param name="targetId">The target document.</param>
    /// <param name="targetNumber">The target number.</param>
    /// <param name="convertedQuantity">The converted quantity.</param>
    public RequisitionDocumentLink(Guid requisitionId, Guid lineId, string targetType, Guid targetId, string targetNumber, decimal convertedQuantity)
    {
        PurchaseRequisitionId = requisitionId;
        PurchaseRequisitionLineId = lineId;
        TargetDocumentType = targetType;
        TargetDocumentId = targetId;
        TargetDocumentNumber = targetNumber;
        ConvertedQuantity = convertedQuantity;
    }

    private RequisitionDocumentLink()
    {
        TargetDocumentType = string.Empty;
        TargetDocumentNumber = string.Empty;
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the requisition.
    /// </summary>
    public Guid PurchaseRequisitionId { get; }

    /// <summary>
    /// Gets the requisition line.
    /// </summary>
    public Guid PurchaseRequisitionLineId { get; }

    /// <summary>
    /// Gets the target type.
    /// </summary>
    public string TargetDocumentType { get; }

    /// <summary>
    /// Gets the target document.
    /// </summary>
    public Guid TargetDocumentId { get; }

    /// <summary>
    /// Gets the target number.
    /// </summary>
    public string TargetDocumentNumber { get; }

    /// <summary>
    /// Gets the target line.
    /// </summary>
    public Guid? TargetDocumentLineId { get; private set; }

    /// <summary>
    /// Gets the converted quantity.
    /// </summary>
    public decimal ConvertedQuantity { get; }

    /// <summary>
    /// Gets the user who converted.
    /// </summary>
    public Guid? CreatedByUserId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the target line and the converting user.
    /// </summary>
    /// <param name="targetLineId">The target line.</param>
    /// <param name="userId">The user.</param>
    public void SetOrigin(Guid? targetLineId, Guid? userId)
    {
        TargetDocumentLineId = targetLineId;
        CreatedByUserId = userId;
    }
}
