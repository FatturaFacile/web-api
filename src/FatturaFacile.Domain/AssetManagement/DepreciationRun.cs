// <copyright file="DepreciationRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>
/// A depreciation run: every depreciable asset charged for one period and ledger, the Laravel table "eam_depreciation_runs". There is at
/// most one run per tenant, period, period type and ledger.
/// </summary>
public sealed class DepreciationRun : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the run number (DEPR-RUN-yyyyMMdd-XXXXX).</summary>
    public string RunNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the period code: "2026-03", "2026-Q1" or "2026".</summary>
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the period type: monthly, quarterly or yearly.</summary>
    public string PeriodType { get; set; } = "monthly";

    /// <summary>Gets or sets the ledger type (see <see cref="AssetLedgers"/>).</summary>
    public string LedgerType { get; set; } = AssetLedgers.Statutory;

    /// <summary>Gets or sets the number of assets that were charged.</summary>
    public int AssetsProcessedCount { get; set; }

    /// <summary>Gets or sets the total of the charges.</summary>
    public decimal TotalDepreciationAmount { get; set; }

    /// <summary>Gets or sets the status: running, calculated or posted.</summary>
    public string Status { get; set; } = "running";

    /// <summary>Gets or sets the fiscal period the run posted to.</summary>
    public Guid? FiscalPeriodId { get; set; }

    /// <summary>Gets or sets the user who ran it.</summary>
    public Guid? ExecutedByUserId { get; set; }

    /// <summary>Gets or sets when the run started.</summary>
    public DateTime? ExecutedAt { get; set; }

    /// <summary>Gets or sets when the run was posted to the general ledger.</summary>
    public DateTime? PostedAt { get; set; }

    /// <summary>Gets or sets the summary of the run (skipped assets, counts), a JSON object.</summary>
    public string? SummaryMetricsJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
