// <copyright file="AssetValuation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>A revaluation, impairment or impairment reversal of an asset, the Laravel table "eam_asset_valuations".</summary>
public sealed class AssetValuation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the asset.</summary>
    public Guid AssetId { get; set; }

    /// <summary>Gets or sets the valuation number (VAL-yyyyMMdd-XXXXXX, or IRV- for a reversal).</summary>
    public string ValuationNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the type: revaluation, impairment or impairment_reversal.</summary>
    public string ValuationType { get; set; } = string.Empty;

    /// <summary>Gets or sets the date of the valuation.</summary>
    public DateOnly ValuationDate { get; set; }

    /// <summary>Gets or sets the carrying amount before the valuation.</summary>
    public decimal CarryingAmountBefore { get; set; }

    /// <summary>Gets or sets the fair value.</summary>
    public decimal FairValue { get; set; }

    /// <summary>Gets or sets the value in use.</summary>
    public decimal ValueInUse { get; set; }

    /// <summary>Gets or sets the recoverable amount, the higher of fair value and value in use.</summary>
    public decimal RecoverableAmount { get; set; }

    /// <summary>Gets or sets the signed adjustment of the carrying amount.</summary>
    public decimal AdjustmentAmount { get; set; }

    /// <summary>Gets or sets the signed part of the adjustment that goes to the revaluation reserve.</summary>
    public decimal RevaluationReserveDelta { get; set; }

    /// <summary>Gets or sets the part of the adjustment that goes to profit or loss.</summary>
    public decimal ImpairmentLossAmount { get; set; }

    /// <summary>Gets or sets the carrying amount after the valuation.</summary>
    public decimal CarryingAmountAfter { get; set; }

    /// <summary>Gets or sets the status: pending, approved or posted.</summary>
    public string Status { get; set; } = "pending";

    /// <summary>Gets or sets the journal entry the valuation was posted to.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets a value indicating whether an approval workflow locks the valuation.</summary>
    public bool IsLocked { get; set; }

    /// <summary>Gets or sets the appraiser.</summary>
    public string? AppraiserName { get; set; }

    /// <summary>Gets or sets the reason.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets the free data of the valuation, a JSON object.</summary>
    public string? MetadataJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
