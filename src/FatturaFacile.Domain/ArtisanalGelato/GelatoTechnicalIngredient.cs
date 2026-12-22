// <copyright file="GelatoTechnicalIngredient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// A technical ingredient in the artisanal gelato catalog ("gelato_technical_ingredients"), either global
/// (<see cref="TenantId"/> is <see langword="null"/>) or tenant-specific.
/// </summary>
public sealed class GelatoTechnicalIngredient : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the unique ingredient code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the localized ingredient name map ("it", "de", "fr", "en") as JSON.</summary>
    public string NameJson { get; set; } = "{}";

    /// <summary>Gets or sets the ingredient category.</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>Gets or sets the sweetening power (POD, sucrose = 100 per 100 g).</summary>
    public decimal Pod { get; set; }

    /// <summary>Gets or sets the anti-freezing power (PAC, sucrose = 100 per 100 g).</summary>
    public decimal Pac { get; set; }

    /// <summary>Gets or sets the milk fat percentage.</summary>
    public decimal MilkFatPercent { get; set; }

    /// <summary>Gets or sets the non-milk fat percentage.</summary>
    public decimal OtherFatPercent { get; set; }

    /// <summary>Gets or sets the skim milk solids non-fat (SLNG) percentage.</summary>
    public decimal SlngPercent { get; set; }

    /// <summary>Gets or sets the total solids percentage.</summary>
    public decimal TotalSolidsPercent { get; set; }

    /// <summary>Gets or sets the water percentage.</summary>
    public decimal WaterPercent { get; set; }

    /// <summary>Gets or sets the sugar percentage.</summary>
    public decimal SugarPercent { get; set; }

    /// <summary>Gets or sets the dissolved solute class, see <see cref="GelatoSoluteClasses"/>.</summary>
    public string SoluteClass { get; set; } = GelatoSoluteClasses.None;

    /// <summary>Gets or sets the fiber percentage.</summary>
    public decimal FiberPercent { get; set; }

    /// <summary>Gets or sets the protein percentage.</summary>
    public decimal ProteinPercent { get; set; }

    /// <summary>Gets or sets the energy in kcal per 100 g.</summary>
    public decimal KcalPer100g { get; set; }

    /// <summary>Gets or sets the cost per kg.</summary>
    public decimal CostPerKg { get; set; }

    /// <summary>Gets or sets the Brix degree, if applicable.</summary>
    public decimal? Brix { get; set; }

    /// <summary>Gets or sets the cocoa butter percentage, if applicable.</summary>
    public decimal? CocoaButterPercent { get; set; }

    /// <summary>Gets or sets the cocoa mass percentage, if applicable.</summary>
    public decimal? CocoaMassPercent { get; set; }

    /// <summary>Gets or sets the allergen code list as JSON.</summary>
    public string AllergensJson { get; set; } = "[]";

    /// <summary>Gets or sets a value indicating whether the ingredient is vegan.</summary>
    public bool IsVegan { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the ingredient is defrosted.</summary>
    public bool IsDefrosted { get; set; }

    /// <summary>Gets or sets a value indicating whether the ingredient is active.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the linked inventory stock item identifier.</summary>
    public Guid? StockItemId { get; set; }

    /// <summary>Gets or sets the number of grams per inventory stock unit.</summary>
    public decimal StockUnitGrams { get; set; } = 1000m;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
