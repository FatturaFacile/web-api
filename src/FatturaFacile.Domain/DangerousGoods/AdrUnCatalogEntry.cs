// <copyright file="AdrUnCatalogEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DangerousGoods;

/// <summary>An entry of the ADR UN catalogue; a row without tenant is global read-only reference data.</summary>
public sealed class AdrUnCatalogEntry : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the key: UN number and packing group (or X).</summary>
    public string CatalogKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the UN number.</summary>
    public string UnNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the Italian proper shipping name.</summary>
    public string ProperShippingNameIt { get; set; } = string.Empty;

    /// <summary>Gets or sets the German proper shipping name.</summary>
    public string ProperShippingNameDe { get; set; } = string.Empty;

    /// <summary>Gets or sets the French proper shipping name.</summary>
    public string ProperShippingNameFr { get; set; } = string.Empty;

    /// <summary>Gets or sets the English proper shipping name.</summary>
    public string ProperShippingNameEn { get; set; } = string.Empty;

    /// <summary>Gets or sets the hazard class.</summary>
    public string HazardClass { get; set; } = string.Empty;

    /// <summary>Gets or sets the classification code.</summary>
    public string? ClassificationCode { get; set; }

    /// <summary>Gets or sets the packing group.</summary>
    public string? PackingGroup { get; set; }

    /// <summary>Gets or sets the hazard labels.</summary>
    public IList<string> Labels { get; set; } = [];

    /// <summary>Gets or sets the tunnel restriction code, in brackets.</summary>
    public string? TunnelRestrictionCode { get; set; }

    /// <summary>Gets or sets the transport category (0 to 4).</summary>
    public int TransportCategory { get; set; } = 2;

    /// <summary>Gets or sets the quantity basis, kg or l.</summary>
    public string QuantityBasis { get; set; } = AdrValues.Kilograms;

    /// <summary>Gets or sets the limited quantity maximum.</summary>
    public decimal? LqMaxQuantity { get; set; }

    /// <summary>Gets or sets the unit of the limited quantity maximum.</summary>
    public string? LqUnit { get; set; }

    /// <summary>Gets or sets the excepted quantity code.</summary>
    public string? EqCode { get; set; }

    /// <summary>Gets or sets the special provisions.</summary>
    public IList<string> SpecialProvisions { get; set; } = [];

    /// <summary>Gets or sets a value indicating whether the substance is environmentally hazardous.</summary>
    public bool EnvironmentalHazard { get; set; }

    /// <summary>Gets or sets a value indicating whether a technical name is required (N.O.S. entries).</summary>
    public bool RequiresTechnicalName { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
