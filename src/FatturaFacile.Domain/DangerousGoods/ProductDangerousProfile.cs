// <copyright file="ProductDangerousProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DangerousGoods;

/// <summary>The dangerous goods data (ADR, CLP, UFI, OPChim) of a catalogue product.</summary>
public sealed class ProductDangerousProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets a value indicating whether the product is a dangerous good.</summary>
    public bool IsDangerousGood { get; set; }

    /// <summary>Gets or sets the UN catalogue entry.</summary>
    public Guid? AdrUnCatalogId { get; set; }

    /// <summary>Gets or sets the Italian technical name.</summary>
    public string? CustomTechnicalNameIt { get; set; }

    /// <summary>Gets or sets the German technical name.</summary>
    public string? CustomTechnicalNameDe { get; set; }

    /// <summary>Gets or sets the French technical name.</summary>
    public string? CustomTechnicalNameFr { get; set; }

    /// <summary>Gets or sets the English technical name.</summary>
    public string? CustomTechnicalNameEn { get; set; }

    /// <summary>Gets or sets the net explosive mass of one unit in kg.</summary>
    public decimal? NetExplosiveMassKg { get; set; }

    /// <summary>Gets or sets the density in kg per litre.</summary>
    public decimal? DensityKgL { get; set; }

    /// <summary>Gets or sets the net content of one sales unit.</summary>
    public decimal? ContentPerUnit { get; set; }

    /// <summary>Gets or sets the unit of the net content, kg or l.</summary>
    public string? ContentUnit { get; set; }

    /// <summary>Gets or sets a value indicating whether the product ships as limited quantity.</summary>
    public bool IsLimitedQuantity { get; set; }

    /// <summary>Gets or sets a value indicating whether the product ships as excepted quantity.</summary>
    public bool IsExceptedQuantity { get; set; }

    /// <summary>Gets or sets the GHS pictograms.</summary>
    public IList<string> GhsPictograms { get; set; } = [];

    /// <summary>Gets or sets the signal word.</summary>
    public string SignalWord { get; set; } = "none";

    /// <summary>Gets or sets the hazard statements.</summary>
    public IList<string> HazardStatements { get; set; } = [];

    /// <summary>Gets or sets the precautionary statements.</summary>
    public IList<string> PrecautionaryStatements { get; set; } = [];

    /// <summary>Gets or sets the unique formula identifier.</summary>
    public string? UfiCode { get; set; }

    /// <summary>Gets or sets the Swiss product register identifier.</summary>
    public string? SwissRpcSzid { get; set; }

    /// <summary>Gets or sets the CAS numbers.</summary>
    public IList<string> CasNumbers { get; set; } = [];

    /// <summary>Gets or sets the EC numbers.</summary>
    public IList<string> EcNumbers { get; set; } = [];

    /// <summary>Gets or sets the storage class (TRGS 510).</summary>
    public string? StorageClassTrgs510 { get; set; }

    /// <summary>Gets or sets the SUVA and VKF notes.</summary>
    public string? SuvaVkfNotes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
