// <copyright file="AssetImprovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>A capitalized improvement of an asset, the Laravel table "eam_asset_improvements".</summary>
public sealed class AssetImprovement : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the asset.</summary>
    public Guid AssetId { get; set; }

    /// <summary>Gets or sets the improvement number (IMP-yyyy-00001).</summary>
    public string ImprovementNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the date of the improvement.</summary>
    public DateOnly ImprovementDate { get; set; }

    /// <summary>Gets or sets the capitalized amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the supplier.</summary>
    public Guid? SupplierId { get; set; }

    /// <summary>Gets or sets the supplier invoice.</summary>
    public Guid? PurchaseInvoiceId { get; set; }

    /// <summary>Gets or sets the number of the supplier invoice.</summary>
    public string? PurchaseInvoiceNumber { get; set; }

    /// <summary>Gets or sets the months the improvement adds to the useful life.</summary>
    public int ExtendsUsefulLifeMonths { get; set; }

    /// <summary>Gets or sets a value indicating whether the tax book takes the improvement too.</summary>
    public bool AffectsTaxBook { get; set; } = true;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = "completed";

    /// <summary>Gets or sets the journal entry the improvement was posted to.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets the free data of the improvement, a JSON object.</summary>
    public string? MetadataJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
