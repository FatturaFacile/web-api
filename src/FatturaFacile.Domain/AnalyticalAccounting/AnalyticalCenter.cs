// <copyright file="AnalyticalCenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AnalyticalAccounting;

/// <summary>
/// A cost or profit center of the management accounting tree (Mod 018): a node with a code, a type, a category, an optional
/// validity window and the defaults that postings on the center inherit. The Laravel table "analytical_centers"; it is not the
/// flat dimension list of the general ledger.
/// </summary>
public sealed class AnalyticalCenter : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the parent center, or null for a root.</summary>
    public Guid? ParentId { get; set; }

    /// <summary>Gets or sets the code, unique in the tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the names by locale, as a JSON object.</summary>
    public string? NameTranslationsJson { get; set; }

    /// <summary>Gets or sets the type: COST_CENTER or PROFIT_CENTER.</summary>
    public string CenterType { get; set; } = "COST_CENTER";

    /// <summary>Gets or sets the category (STRUCTURAL, AUXILIARY, PRODUCTION, LOGISTICS, COMMERCIAL or PROFIT).</summary>
    public string Category { get; set; } = "STRUCTURAL";

    /// <summary>Gets or sets the materialized path "/rootId/.../id/", kept in step with the tree.</summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>Gets or sets the depth in the tree, 0 for a root.</summary>
    public int Depth { get; set; }

    /// <summary>Gets or sets the user who manages the center.</summary>
    public Guid? ManagerUserId { get; set; }

    /// <summary>Gets or sets the name of the manager.</summary>
    public string? ManagerName { get; set; }

    /// <summary>Gets or sets a value indicating whether the center accepts postings.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the first day the center is valid.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the last day the center is valid.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets the profit center that postings on a cost center default to.</summary>
    public Guid? DefaultProfitCenterId { get; set; }

    /// <summary>Gets or sets the project that postings default to.</summary>
    public Guid? DefaultProjectId { get; set; }

    /// <summary>Gets or sets the product line that postings default to.</summary>
    public Guid? DefaultProductLineId { get; set; }

    /// <summary>Gets or sets the cost element type that postings default to.</summary>
    public string? DefaultCostElementType { get; set; }

    /// <summary>Gets or sets free metadata, as JSON.</summary>
    public string? MetadataJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
