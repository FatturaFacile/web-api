// <copyright file="QmcInspectionResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.QualityMaintenance;

/// <summary>The result of one characteristic, a snapshot of the plan item (table "qmc_inspection_results").</summary>
public sealed class QmcInspectionResult : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the inspection.</summary>
    public Guid InspectionId { get; set; }

    /// <summary>Gets or sets the plan item.</summary>
    public Guid? PlanItemId { get; set; }

    /// <summary>Gets or sets the characteristic code.</summary>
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

    /// <summary>Gets or sets a value indicating whether a result is needed to complete.</summary>
    public bool IsMandatory { get; set; } = true;

    /// <summary>Gets or sets the accepted defects.</summary>
    public int? MaxDefects { get; set; }

    /// <summary>Gets or sets the order.</summary>
    public int SortOrder { get; set; }

    /// <summary>Gets or sets the measured value.</summary>
    public decimal? MeasuredValue { get; set; }

    /// <summary>Gets or sets the number of defects.</summary>
    public int? DefectCount { get; set; }

    /// <summary>Gets or sets the verdict.</summary>
    public string? QualitativeResult { get; set; }

    /// <summary>Gets or sets the outcome.</summary>
    public string? Outcome { get; set; }

    /// <summary>Gets or sets the measuring instrument.</summary>
    public Guid? InstrumentId { get; set; }

    /// <summary>Gets or sets when it was measured.</summary>
    public DateTime? MeasuredAt { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
