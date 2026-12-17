// <copyright file="QualityInspection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quality;

/// <summary>An execution of a control plan on a lot, receipt, operation or shipment.</summary>
public sealed class QualityInspection : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the progressive number.</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets the control plan.</summary>
    public Guid ControlPlanId { get; set; }

    /// <summary>Gets or sets the plan version executed.</summary>
    public int PlanVersion { get; set; }

    /// <summary>Gets or sets the trigger stage.</summary>
    public string TriggerStage { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind of source document.</summary>
    public string? SourceType { get; set; }

    /// <summary>Gets or sets the source document.</summary>
    public Guid? SourceId { get; set; }

    /// <summary>Gets or sets the source document number.</summary>
    public string? SourceReference { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the stock lot.</summary>
    public Guid? LotId { get; set; }

    /// <summary>Gets or sets the lot code.</summary>
    public string? LotCode { get; set; }

    /// <summary>Gets or sets the serial number.</summary>
    public string? SerialNumber { get; set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid? SupplierId { get; set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid? CustomerId { get; set; }

    /// <summary>Gets or sets the inspector.</summary>
    public Guid? InspectorId { get; set; }

    /// <summary>Gets or sets the lot quantity.</summary>
    public decimal LotQuantity { get; set; }

    /// <summary>Gets or sets the units to check.</summary>
    public int SampleSize { get; set; }

    /// <summary>Gets or sets the acceptance number.</summary>
    public int? AcceptNumber { get; set; }

    /// <summary>Gets or sets the rejection number.</summary>
    public int? RejectNumber { get; set; }

    /// <summary>Gets or sets when the first measurement was entered.</summary>
    public DateTime? InspectedAt { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = QualityInspectionVocabulary.Pending;

    /// <summary>Gets or sets the result.</summary>
    public string Result { get; set; } = QualityInspectionVocabulary.Pending;

    /// <summary>Gets or sets the reason of the concession.</summary>
    public string? ConcessionNotes { get; set; }

    /// <summary>Gets or sets who granted the concession.</summary>
    public Guid? ConcededBy { get; set; }

    /// <summary>Gets or sets a value indicating whether the source cannot be released.</summary>
    public bool BlocksRelease { get; set; }

    /// <summary>Gets or sets the non-conformity raised by a failure.</summary>
    public Guid? NonconformityId { get; set; }

    /// <summary>Gets or sets when the inspection was evaluated.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
