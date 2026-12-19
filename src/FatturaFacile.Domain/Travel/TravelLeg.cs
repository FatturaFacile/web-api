// <copyright file="TravelLeg.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Travel;

/// <summary>
/// One leg of the itinerary of a trip: a flight, a train, a car transfer or a hotel stay (departure and arrival are the
/// check-in and the check-out) with the cost booked for it.
/// </summary>
public sealed class TravelLeg : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the trip.</summary>
    public Guid TripId { get; set; }

    /// <summary>Gets or sets the position in the itinerary.</summary>
    public int Sequence { get; set; } = 1;

    /// <summary>Gets or sets the kind of leg (see <see cref="TravelLegTypes"/>).</summary>
    public string LegType { get; set; } = TravelLegTypes.Flight;

    /// <summary>Gets or sets where the leg starts.</summary>
    public string? FromLocation { get; set; }

    /// <summary>Gets or sets where the leg ends.</summary>
    public string ToLocation { get; set; } = string.Empty;

    /// <summary>Gets or sets the departure (the check-in of a hotel).</summary>
    public DateTime? DepartsAt { get; set; }

    /// <summary>Gets or sets the arrival (the check-out of a hotel).</summary>
    public DateTime? ArrivesAt { get; set; }

    /// <summary>Gets or sets the carrier or the hotel.</summary>
    public string? Provider { get; set; }

    /// <summary>Gets or sets the booking reference.</summary>
    public string? BookingReference { get; set; }

    /// <summary>Gets or sets the booking status (see <see cref="TravelBookingStatuses"/>).</summary>
    public string BookingStatus { get; set; } = TravelBookingStatuses.Planned;

    /// <summary>Gets or sets the booked cost, in the currency of the trip.</summary>
    public decimal BookedCost { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
