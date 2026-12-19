// <copyright file="TravelLegDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Travel;

/// <summary>One leg of the itinerary of a trip as returned to clients.</summary>
public sealed record TravelLegDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the trip.</summary>
    public Guid TripId { get; init; }

    /// <summary>Gets the position in the itinerary.</summary>
    public int Sequence { get; init; }

    /// <summary>Gets the kind of leg.</summary>
    public string LegType { get; init; } = string.Empty;

    /// <summary>Gets where the leg starts.</summary>
    public string? FromLocation { get; init; }

    /// <summary>Gets where the leg ends.</summary>
    public string ToLocation { get; init; } = string.Empty;

    /// <summary>Gets the departure.</summary>
    public DateTime? DepartsAt { get; init; }

    /// <summary>Gets the arrival.</summary>
    public DateTime? ArrivesAt { get; init; }

    /// <summary>Gets the carrier or the hotel.</summary>
    public string? Provider { get; init; }

    /// <summary>Gets the booking reference.</summary>
    public string? BookingReference { get; init; }

    /// <summary>Gets the booking status.</summary>
    public string BookingStatus { get; init; } = string.Empty;

    /// <summary>Gets the booked cost.</summary>
    public decimal BookedCost { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
