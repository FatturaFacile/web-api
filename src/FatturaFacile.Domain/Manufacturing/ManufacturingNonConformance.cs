// <copyright file="ManufacturingNonConformance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A non-conformance found in production.</summary>
public sealed class ManufacturingNonConformance : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the number.</summary>
    public string NcNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the failed inspection.</summary>
    public Guid? QualityInspectionId { get; set; }

    /// <summary>Gets or sets the production order.</summary>
    public Guid? ProductionOrderId { get; set; }

    /// <summary>Gets or sets the operation.</summary>
    public Guid? ProductionOrderOperationId { get; set; }

    /// <summary>Gets or sets the item.</summary>
    public Guid? ItemId { get; set; }

    /// <summary>Gets or sets minor, major or critical.</summary>
    public string Severity { get; set; } = "major";

    /// <summary>Gets or sets the kind of defect.</summary>
    public string DefectType { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the affected quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the disposition.</summary>
    public string Disposition { get; set; } = "investigating";

    /// <summary>Gets or sets the corrective action.</summary>
    public string? CorrectiveAction { get; set; }

    /// <summary>Gets or sets open or closed.</summary>
    public string Status { get; set; } = "open";

    /// <summary>Gets or sets who raised it.</summary>
    public Guid? ReportedBy { get; set; }

    /// <summary>Gets or sets who closed it.</summary>
    public Guid? ResolvedBy { get; set; }

    /// <summary>Gets or sets when it was closed.</summary>
    public DateTime? ResolvedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
