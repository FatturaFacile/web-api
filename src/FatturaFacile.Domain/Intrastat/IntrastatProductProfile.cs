// <copyright file="IntrastatProductProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Intrastat;

/// <summary>What INTRASTAT needs to know about a product ("intrastat_product_profiles").</summary>
public sealed class IntrastatProductProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets whether the product is goods or a service, see <see cref="IntrastatSupplyKinds"/>.</summary>
    public string SupplyKind { get; set; } = IntrastatSupplyKinds.Goods;

    /// <summary>Gets or sets the CN8 code of the goods.</summary>
    public string? Cn8Code { get; set; }

    /// <summary>Gets or sets the net mass of one unit, in kilograms.</summary>
    public decimal? NetMassKg { get; set; }

    /// <summary>Gets or sets the supplementary units of the CN8 code in one unit of the product.</summary>
    public decimal? SupplementaryUnitsPerUnit { get; set; }

    /// <summary>Gets or sets the CPA code of the service.</summary>
    public string? ServiceCode { get; set; }

    /// <summary>Gets or sets the country of origin of the goods.</summary>
    public string? OriginCountryCode { get; set; }

    /// <summary>Gets or sets the province of origin of the goods.</summary>
    public string? OriginProvinceCode { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
