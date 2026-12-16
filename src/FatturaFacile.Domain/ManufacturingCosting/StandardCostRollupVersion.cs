// <copyright file="StandardCostRollupVersion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ManufacturingCosting;

/// <summary>A versioned multi-level standard cost rollup: simulated (changeable), frozen (the active standard) or archived.</summary>
public sealed class StandardCostRollupVersion : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique per tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the fiscal year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly EffectiveFrom { get; set; }

    /// <summary>Gets or sets the last day of validity, open when null.</summary>
    public DateOnly? EffectiveTo { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = "simulated";

    /// <summary>Gets or sets the statutory valuation standard.</summary>
    public string ValuationStandard { get; set; } = string.Empty;

    /// <summary>Gets or sets the currency.</summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the top level items of the trees.</summary>
    public IList<Guid> RootItemIds { get; set; } = [];

    /// <summary>Gets or sets the number of item summaries.</summary>
    public int ItemsCount { get; set; }

    /// <summary>Gets or sets the number of tree nodes.</summary>
    public int NodesCount { get; set; }

    /// <summary>Gets or sets the sum of the unit costs of the root items.</summary>
    public decimal TotalStandardValue { get; set; }

    /// <summary>Gets or sets the moment of the last calculation.</summary>
    public DateTime? CalculatedAt { get; set; }

    /// <summary>Gets or sets the moment the version was frozen.</summary>
    public DateTime? FrozenAt { get; set; }

    /// <summary>Gets or sets the user who froze the version.</summary>
    public Guid? FrozenBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
