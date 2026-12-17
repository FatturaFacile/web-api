// <copyright file="QualityNonconformity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quality;

/// <summary>A non-conformity of the quality management system (table "qms_nonconformities").</summary>
public sealed class QualityNonconformity : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the number (NC-yyyy-0001).</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the source.</summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>Gets or sets the severity.</summary>
    public string Severity { get; set; } = QualityVocabulary.Minor;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = QualityVocabulary.Open;

    /// <summary>Gets or sets the priority.</summary>
    public string Priority { get; set; } = QualityVocabulary.Medium;

    /// <summary>Gets or sets the department.</summary>
    public string? Department { get; set; }

    /// <summary>Gets or sets the day it was detected.</summary>
    public DateOnly DetectedAt { get; set; }

    /// <summary>Gets or sets who detected it.</summary>
    public Guid? DetectedBy { get; set; }

    /// <summary>Gets or sets the due date.</summary>
    public DateOnly? DueDate { get; set; }

    /// <summary>Gets or sets the owner.</summary>
    public Guid? OwnerId { get; set; }

    /// <summary>Gets or sets the business partner.</summary>
    public Guid? ContactId { get; set; }

    /// <summary>Gets or sets the manufacturing non-conformance it references.</summary>
    public Guid? MfgNonConformanceId { get; set; }

    /// <summary>Gets or sets the audit finding it was raised from.</summary>
    public Guid? AuditFindingId { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the stock lot.</summary>
    public Guid? StockLotId { get; set; }

    /// <summary>Gets or sets the lot number.</summary>
    public string? LotNumber { get; set; }

    /// <summary>Gets or sets the purchase order.</summary>
    public Guid? PurchaseOrderId { get; set; }

    /// <summary>Gets or sets the sales order.</summary>
    public Guid? SalesOrderId { get; set; }

    /// <summary>Gets or sets the production order.</summary>
    public Guid? ProductionOrderId { get; set; }

    /// <summary>Gets or sets the inspection plan.</summary>
    public Guid? InspectionPlanId { get; set; }

    /// <summary>Gets or sets the affected quantity.</summary>
    public decimal? AffectedQuantity { get; set; }

    /// <summary>Gets or sets the blocked quantity.</summary>
    public decimal? BlockedQuantity { get; set; }

    /// <summary>Gets or sets the containment type.</summary>
    public string? ContainmentType { get; set; }

    /// <summary>Gets or sets the immediate action.</summary>
    public string? ContainmentAction { get; set; }

    /// <summary>Gets or sets when the containment was carried out.</summary>
    public DateTime? ContainmentCompletedAt { get; set; }

    /// <summary>Gets or sets the root cause.</summary>
    public string? RootCause { get; set; }

    /// <summary>Gets or sets the cost of non-quality.</summary>
    public decimal? NonQualityCost { get; set; }

    /// <summary>Gets or sets the currency of the cost.</summary>
    public string? CostCurrency { get; set; }

    /// <summary>Gets or sets when it was closed or cancelled.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>Gets or sets who closed it.</summary>
    public Guid? ClosedBy { get; set; }

    /// <summary>Gets or sets the closure notes or the cancellation reason.</summary>
    public string? ClosureNotes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
