// <copyright file="CustomsTariffRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>A rate of a tariff grid.</summary>
public sealed record CustomsTariffRateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the grid.</summary>
    public Guid TariffGridId { get; init; }

    /// <summary>Gets the country of destination; none for any destination.</summary>
    public string? DestinationCountry { get; init; }

    /// <summary>Gets the lowest weight in kilograms.</summary>
    public decimal MinWeightKg { get; init; }

    /// <summary>Gets the highest weight in kilograms.</summary>
    public decimal? MaxWeightKg { get; init; }

    /// <summary>Gets the lowest volume in cubic metres.</summary>
    public decimal MinVolumeM3 { get; init; }

    /// <summary>Gets the highest volume in cubic metres.</summary>
    public decimal? MaxVolumeM3 { get; init; }

    /// <summary>Gets the basis: "flat", "per_kg" or "per_m3".</summary>
    public string Basis { get; init; } = string.Empty;

    /// <summary>Gets the rate.</summary>
    public decimal Rate { get; init; }

    /// <summary>Gets the lowest price.</summary>
    public decimal MinimumCharge { get; init; }
}
