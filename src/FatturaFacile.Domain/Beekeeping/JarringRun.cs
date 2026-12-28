// <copyright file="JarringRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Beekeeping;

/// <summary>
/// Honey of one extraction batch packed in jars of one format under a jar lot code ("bee_jarring_runs").
/// </summary>
public sealed class JarringRun : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the extraction batch.</summary>
    public Guid ExtractionBatchId { get; set; }

    /// <summary>Gets or sets the jar lot code, unique in the tenant.</summary>
    public string JarLotCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the jarring date.</summary>
    public DateOnly JarredOn { get; set; }

    /// <summary>Gets or sets the jar format in grams.</summary>
    public int JarFormatG { get; set; }

    /// <summary>Gets or sets the number of jars.</summary>
    public int JarsCount { get; set; }

    /// <summary>Gets or sets the net honey in kilograms.</summary>
    public decimal NetKg { get; set; }

    /// <summary>Gets or sets the best-before date.</summary>
    public DateOnly BestBefore { get; set; }

    /// <summary>Gets or sets the country of origin.</summary>
    public string OriginCountry { get; set; } = string.Empty;

    /// <summary>Gets or sets the warehouse the packaging is taken from.</summary>
    public Guid? WarehouseId { get; set; }

    /// <summary>Gets or sets the jar product.</summary>
    public Guid? JarProductId { get; set; }

    /// <summary>Gets or sets the cap product.</summary>
    public Guid? CapProductId { get; set; }

    /// <summary>Gets or sets the label product.</summary>
    public Guid? LabelProductId { get; set; }

    /// <summary>Gets or sets the JSON array of the booked stock movement identifiers.</summary>
    public string? StockMovementsJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
