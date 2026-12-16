// <copyright file="DepreciationSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>The depreciation of one asset book for one period, the Laravel table "eam_depreciation_schedules" (written by the depreciation runs).</summary>
public sealed class DepreciationSchedule : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the asset.</summary>
    public Guid AssetId { get; set; }

    /// <summary>Gets or sets the depreciation run that produced the row.</summary>
    public Guid? RunId { get; set; }

    /// <summary>Gets or sets the ledger type (see <see cref="AssetLedgers"/>).</summary>
    public string LedgerType { get; set; } = AssetLedgers.Statutory;

    /// <summary>Gets or sets the period code: "2026-03", "2026-Q1" or "2026".</summary>
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the period type: monthly, quarterly or yearly.</summary>
    public string PeriodType { get; set; } = "yearly";

    /// <summary>Gets or sets the depreciation method used.</summary>
    public string DepreciationMethod { get; set; } = "straight_line";

    /// <summary>Gets or sets the book value at the start of the period.</summary>
    public decimal OpeningBookValue { get; set; }

    /// <summary>Gets or sets the charge of the period.</summary>
    public decimal DepreciationAmount { get; set; }

    /// <summary>Gets or sets the book value at the end of the period.</summary>
    public decimal ClosingBookValue { get; set; }

    /// <summary>Gets or sets the accumulated depreciation at the end of the period.</summary>
    public decimal AccumulatedDepreciation { get; set; }

    /// <summary>Gets or sets the units produced in the period.</summary>
    public decimal UnitsProduced { get; set; }

    /// <summary>Gets or sets the status: calculated or posted.</summary>
    public string Status { get; set; } = "calculated";

    /// <summary>Gets or sets the journal entry the charge was posted to.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets when the charge was calculated.</summary>
    public DateTime? CalculatedAt { get; set; }

    /// <summary>Gets or sets when the charge was posted.</summary>
    public DateTime? PostedAt { get; set; }

    /// <summary>Gets or sets the parameters the charge was calculated with, a JSON object.</summary>
    public string? CalculationSnapshotJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
