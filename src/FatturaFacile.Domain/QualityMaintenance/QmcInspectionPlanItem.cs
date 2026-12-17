// <copyright file="QmcInspectionPlanItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.QualityMaintenance;

/// <summary>A characteristic of an inspection plan (table "qmc_inspection_plan_items").</summary>
public sealed class QmcInspectionPlanItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the plan.</summary>
    public Guid PlanId { get; set; }

    /// <summary>Gets or sets the code, unique in the plan.</summary>
    public string CharacteristicCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the characteristic type.</summary>
    public string InspectionType { get; set; } = QmcVocabulary.Quantitative;

    /// <summary>Gets or sets the unit of measure.</summary>
    public string? Unit { get; set; }

    /// <summary>Gets or sets the nominal value.</summary>
    public decimal? Nominal { get; set; }

    /// <summary>Gets or sets the lower specification limit.</summary>
    public decimal? Lsl { get; set; }

    /// <summary>Gets or sets the upper specification limit.</summary>
    public decimal? Usl { get; set; }

    /// <summary>Gets or sets the width of the warning zone as a percentage.</summary>
    public decimal WarningMarginPct { get; set; } = 10m;

    /// <summary>Gets or sets the severity.</summary>
    public string Severity { get; set; } = QmcVocabulary.Minor;

    /// <summary>Gets or sets the type of instrument to use.</summary>
    public string? InstrumentType { get; set; }

    /// <summary>Gets or sets a value indicating whether a result is needed to complete.</summary>
    public bool IsMandatory { get; set; } = true;

    /// <summary>Gets or sets the order.</summary>
    public int SortOrder { get; set; }

    /// <summary>Gets or sets the accepted defects of an attribute characteristic.</summary>
    public int? MaxDefects { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
