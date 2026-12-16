// <copyright file="BillOfMaterialsComponent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A line of a bill of materials.</summary>
public sealed class BillOfMaterialsComponent : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the bill of materials.</summary>
    public Guid BomId { get; set; }

    /// <summary>Gets or sets the consumed item.</summary>
    public Guid ComponentItemId { get; set; }

    /// <summary>Gets or sets the order of the line.</summary>
    public int Sequence { get; set; }

    /// <summary>Gets or sets the quantity per base quantity.</summary>
    public decimal QuantityPer { get; set; }

    /// <summary>Gets or sets the unit of measure.</summary>
    public string Uom { get; set; } = "PCS";

    /// <summary>Gets or sets the scrap percentage.</summary>
    public decimal ScrapPercentage { get; set; }

    /// <summary>Gets or sets the yield percentage.</summary>
    public decimal YieldPercentage { get; set; } = 100m;

    /// <summary>Gets or sets a value indicating whether the line is exploded through without being stocked.</summary>
    public bool IsPhantom { get; set; }

    /// <summary>Gets or sets the issue method.</summary>
    public string IssueMethod { get; set; } = "manual";

    /// <summary>Gets or sets the routing operation that consumes the line.</summary>
    public int? OperationSequence { get; set; }

    /// <summary>Gets or sets the scrap quantity independent of the lot size.</summary>
    public decimal FixedScrapQuantity { get; set; }

    /// <summary>Gets or sets the substitute items, in order of preference.</summary>
    public IList<Guid> SubstituteItemIds { get; set; } = [];

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Computes the gross quantity, scrap, yield and fixed scrap included.</summary>
    /// <param name="ratio">The parent quantity divided by the base quantity.</param>
    /// <returns>The quantity.</returns>
    public decimal GrossQuantity(decimal ratio)
    {
        var yield = YieldPercentage > 0m ? YieldPercentage / 100m : 1m;
        return (QuantityPer * ratio * (1m + (ScrapPercentage / 100m)) / yield) + FixedScrapQuantity;
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
