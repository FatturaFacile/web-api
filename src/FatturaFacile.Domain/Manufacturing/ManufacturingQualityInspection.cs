// <copyright file="ManufacturingQualityInspection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>An inspection at receipt, operation or final point.</summary>
public sealed class ManufacturingQualityInspection : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the number.</summary>
    public string InspectionNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the plan.</summary>
    public Guid QualityPlanId { get; set; }

    /// <summary>Gets or sets receipt, operation or final.</summary>
    public string InspectionPoint { get; set; } = string.Empty;

    /// <summary>Gets or sets the production order.</summary>
    public Guid? ProductionOrderId { get; set; }

    /// <summary>Gets or sets the operation.</summary>
    public Guid? ProductionOrderOperationId { get; set; }

    /// <summary>Gets or sets the inspected receipt.</summary>
    public Guid? MaterialMovementId { get; set; }

    /// <summary>Gets or sets the item.</summary>
    public Guid? ItemId { get; set; }

    /// <summary>Gets or sets the inspector.</summary>
    public Guid? InspectorId { get; set; }

    /// <summary>Gets or sets the sample size.</summary>
    public int SampleSize { get; set; } = 1;

    /// <summary>Gets or sets the defects, out of tolerance values included.</summary>
    public int DefectCount { get; set; }

    /// <summary>Gets or sets the quantity inspected.</summary>
    public decimal QuantityInspected { get; set; }

    /// <summary>Gets or sets the quantity accepted.</summary>
    public decimal QuantityAccepted { get; set; }

    /// <summary>Gets or sets the quantity rejected.</summary>
    public decimal QuantityRejected { get; set; }

    /// <summary>Gets or sets passed or failed.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets when it was made.</summary>
    public DateTime InspectedAt { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the measured results as JSON.</summary>
    public string? CharacteristicResults { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
