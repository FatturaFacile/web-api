// <copyright file="RtiSanitationCycle.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>A washing, decontamination or inspection of a unit.</summary>
public sealed class RtiSanitationCycle : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the unit id.</summary>
    public Guid UnitId { get; set; }

    /// <summary>Gets or sets the cycle type.</summary>
    public string CycleType { get; set; } = RtiVocabulary.StandardWash;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = RtiVocabulary.Scheduled;

    /// <summary>Gets or sets the previous product id.</summary>
    public Guid? PreviousProductId { get; set; }

    /// <summary>Gets or sets the previous hazard or allergen.</summary>
    public string? PreviousHazardOrAllergen { get; set; }

    /// <summary>Gets or sets the started at.</summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>Gets or sets the completed at.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets the certificate number.</summary>
    public string? CertificateNumber { get; set; }

    /// <summary>Gets or sets the performed by.</summary>
    public string? PerformedBy { get; set; }

    /// <summary>Gets or sets the next inspection valid until.</summary>
    public DateOnly? NextInspectionValidUntil { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
