// <copyright file="GelatoChocolateGanacheSpec.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// Ganache water activity, shelf life and tempering specification for a recipe ("gelato_chocolate_ganache_specs").
/// </summary>
public sealed class GelatoChocolateGanacheSpec : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the owning recipe identifier.</summary>
    public Guid RecipeId { get; set; }

    /// <summary>Gets or sets the chocolate type ("dark", "milk", "white").</summary>
    public string ChocolateType { get; set; } = GelatoChocolateTypes.Dark;

    /// <summary>Gets or sets the cocoa butter percentage.</summary>
    public decimal CocoaButterPercent { get; set; }

    /// <summary>Gets or sets the cocoa mass percentage.</summary>
    public decimal CocoaMassPercent { get; set; }

    /// <summary>Gets or sets the calculated water percentage.</summary>
    public decimal WaterPercent { get; set; }

    /// <summary>Gets or sets the calculated Norrish water activity (a_w).</summary>
    public decimal WaterActivity { get; set; }

    /// <summary>Gets or sets the estimated shelf life in days.</summary>
    public int ShelfLifeDays { get; set; }

    /// <summary>Gets or sets the microbial risk band ("low", "moderate", "high").</summary>
    public string RiskBand { get; set; } = "low";

    /// <summary>Gets or sets the tempering curve reference, measured values and validation JSON.</summary>
    public string? TemperingCurveJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
