// <copyright file="AssetDisposal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>The sale, scrapping, retirement, donation or loss of an asset or of a share of it, the Laravel table "eam_asset_disposals".</summary>
public sealed class AssetDisposal : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the asset.</summary>
    public Guid AssetId { get; set; }

    /// <summary>Gets or sets the disposal number (DSP-yyyyMMdd-XXXXXX).</summary>
    public string DisposalNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the type (see <see cref="AssetLookups.DisposalTypes"/>).</summary>
    public string DisposalType { get; set; } = string.Empty;

    /// <summary>Gets or sets the date of the disposal.</summary>
    public DateOnly DisposalDate { get; set; }

    /// <summary>Gets or sets the gross cost derecognised.</summary>
    public decimal AssetCostAtDisposal { get; set; }

    /// <summary>Gets or sets the accumulated depreciation derecognised.</summary>
    public decimal AccumulatedDepreciationAtDisposal { get; set; }

    /// <summary>Gets or sets the carrying amount derecognised.</summary>
    public decimal CarryingAmountAtDisposal { get; set; }

    /// <summary>Gets or sets the proceeds.</summary>
    public decimal ProceedsAmount { get; set; }

    /// <summary>Gets or sets the costs of the disposal.</summary>
    public decimal DisposalCosts { get; set; }

    /// <summary>Gets or sets the statutory gain (positive) or loss (negative).</summary>
    public decimal GainLossAmount { get; set; }

    /// <summary>Gets or sets the percentage of the asset disposed of (0 to 100).</summary>
    public decimal DisposedPercentage { get; set; } = 100m;

    /// <summary>Gets or sets a value indicating whether only a share of the asset was disposed of.</summary>
    public bool IsPartial { get; set; }

    /// <summary>Gets or sets the buyer.</summary>
    public Guid? BuyerContactId { get; set; }

    /// <summary>Gets or sets the sales invoice of the sale.</summary>
    public Guid? SalesInvoiceId { get; set; }

    /// <summary>Gets or sets the number of the disposal document.</summary>
    public string? DisposalDocumentNumber { get; set; }

    /// <summary>Gets or sets the carrying amount of the tax book derecognised.</summary>
    public decimal? FiscalCarryingAmountAtDisposal { get; set; }

    /// <summary>Gets or sets the tax gain or loss.</summary>
    public decimal? FiscalGainLossAmount { get; set; }

    /// <summary>Gets or sets the years the taxable gain is spread over (1 to 5).</summary>
    public int? FiscalGainSpreadYears { get; set; }

    /// <summary>Gets or sets the status: pending or completed.</summary>
    public string Status { get; set; } = "pending";

    /// <summary>Gets or sets the journal entry the disposal was posted to.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets a value indicating whether an approval workflow locks the disposal.</summary>
    public bool IsLocked { get; set; }

    /// <summary>Gets or sets the reason.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets when the disposal was completed.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets the free data of the disposal (the book shares and gains), a JSON object.</summary>
    public string? MetadataJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
