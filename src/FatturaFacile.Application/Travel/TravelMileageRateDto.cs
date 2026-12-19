// <copyright file="TravelMileageRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Travel;

/// <summary>A row of the mileage rate table as returned to clients.</summary>
public sealed record TravelMileageRateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the jurisdiction.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the vehicle type.</summary>
    public string VehicleType { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the reimbursement per kilometre.</summary>
    public decimal RatePerKm { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
