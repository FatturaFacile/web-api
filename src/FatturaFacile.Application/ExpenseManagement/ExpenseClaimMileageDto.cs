// <copyright file="ExpenseClaimMileageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The journey of a mileage line.</summary>
public sealed record ExpenseClaimMileageDto
{
    /// <summary>Gets the identifier of the claim.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the start of the journey.</summary>
    public string OriginAddress { get; init; } = string.Empty;

    /// <summary>Gets the end of the journey.</summary>
    public string DestinationAddress { get; init; } = string.Empty;

    /// <summary>Gets the intermediate stops.</summary>
    public IReadOnlyList<string> WaypointAddresses { get; init; } = [];

    /// <summary>Gets the kilometres charged.</summary>
    public decimal DistanceKm { get; init; }

    /// <summary>Gets a value indicating whether the journey is a round trip.</summary>
    public bool IsRoundTrip { get; init; }

    /// <summary>Gets the vehicle class of the rate.</summary>
    public string VehicleClassCode { get; init; } = string.Empty;

    /// <summary>Gets the make and the model of the vehicle.</summary>
    public string? VehicleMakeModel { get; init; }

    /// <summary>Gets the rate per kilometre.</summary>
    public decimal RatePerKm { get; init; }

    /// <summary>Gets the amount to reimburse.</summary>
    public decimal CalculatedAmount { get; init; }

    /// <summary>Gets the origin of the rate.</summary>
    public string CalculationSource { get; init; } = string.Empty;

    /// <summary>Gets the date the rate applies from.</summary>
    public DateOnly? RateEffectiveDate { get; init; }

    /// <summary>Gets the period of the rate.</summary>
    public string? RatePeriod { get; init; }
}
