// <copyright file="MealBookingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeClockDetails;

/// <summary>A meal booked by or for a user.</summary>
public sealed record MealBookingDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the user.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the local day of the meal.</summary>
    public DateOnly MealDate { get; init; }

    /// <summary>Gets the kind of meal.</summary>
    public string MealType { get; init; } = string.Empty;

    /// <summary>Gets the instant of the booking, in local time (Europe/Zurich).</summary>
    public string OccurredAt { get; init; } = string.Empty;

    /// <summary>Gets where the booking came from.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the note.</summary>
    public string? Note { get; init; }

    /// <summary>Gets who made the booking.</summary>
    public Guid? CreatedBy { get; init; }
}
