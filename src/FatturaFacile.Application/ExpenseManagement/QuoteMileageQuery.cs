// <copyright file="QuoteMileageQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Quotes the reimbursement of a journey with the car of the employee before it is claimed.</summary>
public sealed record QuoteMileageQuery : IQuery<ExpenseMileageQuoteDto>
{
    /// <summary>Gets the day of the journey.</summary>
    public DateOnly? ExpenseDate { get; init; }

    /// <summary>Gets the day the rate must apply on, when the journey has no date yet.</summary>
    public DateOnly? OnDate { get; init; }

    /// <summary>Gets the origin.</summary>
    public string? OriginAddress { get; init; }

    /// <summary>Gets the destination.</summary>
    public string? DestinationAddress { get; init; }

    /// <summary>Gets the stops in between.</summary>
    public IReadOnlyList<string>? WaypointAddresses { get; init; }

    /// <summary>Gets the one-way distance in kilometres.</summary>
    public decimal? DistanceKm { get; init; }

    /// <summary>Gets a value indicating whether the distance is travelled twice.</summary>
    public bool? IsRoundTrip { get; init; }

    /// <summary>Gets the vehicle of the employee.</summary>
    public Guid? VehicleId { get; init; }

    /// <summary>Gets the code of the vehicle in the rate tables.</summary>
    public string? VehicleClassCode { get; init; }

    /// <summary>Gets the make and model of the vehicle.</summary>
    public string? VehicleMakeModel { get; init; }

    /// <summary>Gets the table the employee asks for.</summary>
    public string? CalculationSource { get; init; }

    /// <summary>Gets the yearly kilometres bracket.</summary>
    public int? AnnualKmBracket { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the project the journey is charged to.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets a value indicating whether the journey is billed to the customer.</summary>
    public bool? BillableToCustomer { get; init; }
}
