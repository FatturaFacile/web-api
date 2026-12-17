// <copyright file="ItemRevision.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Plm;

/// <summary>A revision of a manufacturing item with its lifecycle, structures, drawings and compliance data.</summary>
public sealed class ItemRevision : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the manufacturing item.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the revision label, unique per item.</summary>
    public string Revision { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = PlmVocabulary.Draft;

    /// <summary>Gets or sets the lifecycle state.</summary>
    public string LifecycleState { get; set; } = PlmVocabulary.InDesignPrototype;

    /// <summary>Gets or sets the revision this one derives from.</summary>
    public Guid? ParentRevisionId { get; set; }

    /// <summary>Gets or sets the engineering part number.</summary>
    public string? EngineeringPartNumber { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the engineering bill of materials as JSON.</summary>
    public string? EbomStructureJson { get; set; }

    /// <summary>Gets or sets the manufacturing bill of materials.</summary>
    public Guid? MbomId { get; set; }

    /// <summary>Gets or sets the routing.</summary>
    public Guid? RoutingId { get; set; }

    /// <summary>Gets or sets the CAD drawings as a JSON list.</summary>
    public string? CadDrawingPdfAndStepFileIds { get; set; }

    /// <summary>Gets or sets a value indicating whether the revision complies with RoHS and REACH.</summary>
    public bool RohsAndReachCompliant { get; set; }

    /// <summary>Gets or sets a value indicating whether the revision complies with the conflict minerals rules.</summary>
    public bool ConflictMineralsCompliant { get; set; }

    /// <summary>Gets or sets the reference of the technical file.</summary>
    public string? TechnicalFileRef { get; set; }

    /// <summary>Gets or sets the regulatory data as JSON.</summary>
    public string? RegulatoryMetadataJson { get; set; }

    /// <summary>Gets or sets a value indicating whether the shop floor drawings are marked obsolete.</summary>
    public bool MesDrawingObsoleteWatermark { get; set; }

    /// <summary>Gets or sets the revision that replaced this one.</summary>
    public Guid? SupersededByRevisionId { get; set; }

    /// <summary>Gets or sets the audit trail as a JSON list.</summary>
    public string? AuditTrailJson { get; set; }

    /// <summary>Gets or sets the summary of the change.</summary>
    public string? ChangeSummary { get; set; }

    /// <summary>Gets or sets the change order that produced the revision.</summary>
    public Guid? ChangeOrderId { get; set; }

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly? EffectiveFrom { get; set; }

    /// <summary>Gets or sets the time of the release.</summary>
    public DateTime? ReleasedAt { get; set; }

    /// <summary>Gets or sets the time of the retirement.</summary>
    public DateTime? ObsoletedAt { get; set; }

    /// <summary>Gets a value indicating whether the shop floor must not use the drawings of the revision.</summary>
    public bool IsObsoleteForMes =>
        MesDrawingObsoleteWatermark
        || string.Equals(Status, PlmVocabulary.Obsolete, StringComparison.Ordinal)
        || string.Equals(LifecycleState, PlmVocabulary.ObsoleteBlocked, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
