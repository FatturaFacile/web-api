// <copyright file="CreateMileageClaimCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Travel;

/// <summary>
/// Claims the reimbursement of a journey with the own vehicle of the employee: the kilometres (doubled for a round trip) at the
/// rate of the company for the jurisdiction of the trip, the year of the journey and the vehicle type. With a claim identifier it
/// replaces that claim instead, calculating the amount again with the rate in force.
/// </summary>
public sealed record CreateMileageClaimCommand : ICommand<TravelMileageClaimDto>, ITransactionalRequest
{
    /// <summary>Gets the trip.</summary>
    public Guid TripId { get; init; }

    /// <summary>Gets the claim to replace, or null to create one.</summary>
    public Guid? ClaimId { get; init; }

    /// <summary>Gets the day of the journey.</summary>
    public DateOnly? TravelDate { get; init; }

    /// <summary>Gets where the journey starts.</summary>
    public string? FromLocation { get; init; }

    /// <summary>Gets where the journey ends.</summary>
    public string? ToLocation { get; init; }

    /// <summary>Gets the vehicle type (car, motorcycle or bicycle).</summary>
    public string? VehicleType { get; init; }

    /// <summary>Gets a value indicating whether the distance is travelled twice.</summary>
    public bool? RoundTrip { get; init; }

    /// <summary>Gets the one-way distance in kilometres.</summary>
    public decimal? DistanceKm { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
