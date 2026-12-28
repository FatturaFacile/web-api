// <copyright file="CustomsTariffGridRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>A rate of a tariff grid for a range of weight and volume ("customs_tariff_grid_rates").</summary>
public sealed class CustomsTariffGridRate : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the grid.</summary>
    public Guid TariffGridId { get; set; }

    /// <summary>Gets or sets the country of destination; none for any destination.</summary>
    public string? DestinationCountry { get; set; }

    /// <summary>Gets or sets the lowest weight in kilograms.</summary>
    public decimal MinWeightKg { get; set; }

    /// <summary>Gets or sets the highest weight in kilograms; none for no limit.</summary>
    public decimal? MaxWeightKg { get; set; }

    /// <summary>Gets or sets the lowest volume in cubic metres.</summary>
    public decimal MinVolumeM3 { get; set; }

    /// <summary>Gets or sets the highest volume in cubic metres; none for no limit.</summary>
    public decimal? MaxVolumeM3 { get; set; }

    /// <summary>Gets or sets the basis, see <see cref="CustomsRateBases"/>.</summary>
    public string Basis { get; set; } = CustomsRateBases.Flat;

    /// <summary>Gets or sets the rate.</summary>
    public decimal Rate { get; set; }

    /// <summary>Gets or sets the lowest price.</summary>
    public decimal MinimumCharge { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
