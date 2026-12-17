// <copyright file="QmcInspection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.QualityMaintenance;

/// <summary>An inspection executed from a plan revision (table "qmc_inspections").</summary>
public sealed class QmcInspection : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the number (INSP-yyyy-0001).</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets the plan.</summary>
    public Guid PlanId { get; set; }

    /// <summary>Gets or sets the plan revision.</summary>
    public int PlanRevision { get; set; } = 1;

    /// <summary>Gets or sets the type, copied from the plan scope.</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = QmcVocabulary.Pending;

    /// <summary>Gets or sets the disposition computed from the results.</summary>
    public string? ComputedStatus { get; set; }

    /// <summary>Gets or sets the lot number.</summary>
    public string? LotNumber { get; set; }

    /// <summary>Gets or sets the serial number.</summary>
    public string? SerialNumber { get; set; }

    /// <summary>Gets or sets the kind of referenced record.</summary>
    public string? ReferenceType { get; set; }

    /// <summary>Gets or sets the referenced record.</summary>
    public string? ReferenceId { get; set; }

    /// <summary>Gets or sets the label of the referenced record.</summary>
    public string? ReferenceLabel { get; set; }

    /// <summary>Gets or sets the inspector.</summary>
    public Guid? InspectorId { get; set; }

    /// <summary>Gets or sets the measuring instrument.</summary>
    public Guid? InstrumentId { get; set; }

    /// <summary>Gets or sets when the first results were recorded.</summary>
    public DateTime? InspectedAt { get; set; }

    /// <summary>Gets or sets the inspected quantity.</summary>
    public decimal? QuantityInspected { get; set; }

    /// <summary>Gets or sets the rejected quantity.</summary>
    public decimal QuantityRejected { get; set; }

    /// <summary>Gets or sets the notes of the disposition.</summary>
    public string? DispositionNotes { get; set; }

    /// <summary>Gets or sets who overrode the computed disposition.</summary>
    public Guid? OverriddenBy { get; set; }

    /// <summary>Gets or sets a value indicating whether a rejection raises a non-conformity.</summary>
    public bool AutoNcr { get; set; } = true;

    /// <summary>Gets or sets the non-conformity raised.</summary>
    public Guid? NcrId { get; set; }

    /// <summary>Gets or sets when it was completed.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets who completed it.</summary>
    public Guid? CompletedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
