// <copyright file="SaveLegCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Travel;

/// <summary>Adds a leg to the itinerary of a trip, or replaces the one with the given identifier.</summary>
public sealed record SaveLegCommand : ICommand<TravelLegDto>, ITransactionalRequest
{
    /// <summary>Gets the trip.</summary>
    public Guid TripId { get; init; }

    /// <summary>Gets the leg to replace, or null to add one.</summary>
    public Guid? LegId { get; init; }

    /// <summary>Gets the kind of leg (flight, train, car or hotel).</summary>
    public string? LegType { get; init; }

    /// <summary>Gets the position in the itinerary; the next one when not sent.</summary>
    public int? Sequence { get; init; }

    /// <summary>Gets where the leg starts.</summary>
    public string? FromLocation { get; init; }

    /// <summary>Gets where the leg ends.</summary>
    public string? ToLocation { get; init; }

    /// <summary>Gets the departure (the check-in of a hotel).</summary>
    public DateTime? DepartsAt { get; init; }

    /// <summary>Gets the arrival (the check-out of a hotel).</summary>
    public DateTime? ArrivesAt { get; init; }

    /// <summary>Gets the carrier or the hotel.</summary>
    public string? Provider { get; init; }

    /// <summary>Gets the booking reference.</summary>
    public string? BookingReference { get; init; }

    /// <summary>Gets the booking status (planned, booked or cancelled); planned for a new leg when not sent.</summary>
    public string? BookingStatus { get; init; }

    /// <summary>Gets the booked cost; zero for a new leg when not sent.</summary>
    public decimal? BookedCost { get; init; }

    /// <summary>Gets the currency (EUR or CHF); the one of the trip when not sent.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
