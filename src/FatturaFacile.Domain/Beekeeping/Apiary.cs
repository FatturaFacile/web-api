// <copyright file="Apiary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Beekeeping;

/// <summary>
/// An apiary (stand): a place where hives stand, with the registry code of the country ("bee_apiaries").
/// </summary>
public sealed class Apiary : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the apiary code, unique among the live apiaries of the tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the country code ("IT" or "CH").</summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>Gets or sets the municipality.</summary>
    public string? Municipality { get; set; }

    /// <summary>Gets or sets the province (IT) or canton (CH).</summary>
    public string? ProvinceCanton { get; set; }

    /// <summary>Gets or sets the registry code: BDA apiary code (IT) or Bienenstand number (CH).</summary>
    public string? RegistryCode { get; set; }

    /// <summary>Gets or sets the apiary type ("stationary" or "nomadic").</summary>
    public string ApiaryType { get; set; } = "stationary";

    /// <summary>Gets or sets the WGS84 latitude.</summary>
    public decimal? Latitude { get; set; }

    /// <summary>Gets or sets the WGS84 longitude.</summary>
    public decimal? Longitude { get; set; }

    /// <summary>Gets or sets the altitude in metres.</summary>
    public int? AltitudeM { get; set; }

    /// <summary>Gets or sets the foraging radius of the bees in metres.</summary>
    public int ForagingRadiusM { get; set; } = BeekeepingParameters.ForagingRadiusM;

    /// <summary>Gets or sets the flora notes.</summary>
    public string? FloraNotes { get; set; }

    /// <summary>Gets or sets the blooming calendar notes.</summary>
    public string? BloomingCalendar { get; set; }

    /// <summary>Gets or sets the weather notes.</summary>
    public string? WeatherNotes { get; set; }

    /// <summary>Gets or sets a value indicating whether the apiary is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
