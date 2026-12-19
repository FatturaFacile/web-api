// <copyright file="TravelMileageClaimDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Travel;

/// <summary>A mileage claim of a trip as returned to clients.</summary>
public sealed record TravelMileageClaimDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the trip.</summary>
    public Guid TripId { get; init; }

    /// <summary>Gets the day of the journey.</summary>
    public DateOnly TravelDate { get; init; }

    /// <summary>Gets where the journey starts.</summary>
    public string FromLocation { get; init; } = string.Empty;

    /// <summary>Gets where the journey ends.</summary>
    public string ToLocation { get; init; } = string.Empty;

    /// <summary>Gets the vehicle type.</summary>
    public string VehicleType { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the distance is travelled twice.</summary>
    public bool RoundTrip { get; init; }

    /// <summary>Gets the one-way distance in kilometres.</summary>
    public decimal DistanceKm { get; init; }

    /// <summary>Gets the reimbursement per kilometre in force when the claim was saved.</summary>
    public decimal RatePerKm { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the reimbursed amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
