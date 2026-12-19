// <copyright file="TravelErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Travel;

/// <summary>The business errors of the travel expense module.</summary>
public static class TravelErrors
{
    /// <summary>The caller may not do this in travel expense.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException Forbidden() =>
        new("travel_forbidden", "You are not allowed to do this in travel expense.");

    /// <summary>The per-diem rate does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException PerDiemRateNotFound() => new("travel_per_diem_rate_not_found", "Per-diem rate not found.", parameters: null);

    /// <summary>The mileage rate does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException MileageRateNotFound() => new("travel_mileage_rate_not_found", "Mileage rate not found.", parameters: null);

    /// <summary>The trip does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException TripNotFound() => new("travel_trip_not_found", "Trip not found.", parameters: null);

    /// <summary>A per-diem rate already exists for the key.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PerDiemRateExists() => new(
        "travel_per_diem_rate_exists",
        "year",
        "A per-diem rate already exists for this jurisdiction, year, scope and country.");

    /// <summary>A mileage rate already exists for the key.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException MileageRateExists() => new(
        "travel_mileage_rate_exists",
        "year",
        "A mileage rate already exists for this jurisdiction, year and vehicle type.");

    /// <summary>A trip is requested for another employee by someone who is not a manager.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException OwnTripOnly() => new(
        "travel_trip_own_only",
        "user_id",
        "You can only request trips for yourself.");

    /// <summary>The employee of a trip is not a member of the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException EmployeeNotMember() => new(
        "travel_employee_not_member",
        "user_id",
        "The selected user id is invalid.");

    /// <summary>The advance exceeds the estimated budget.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException AdvanceExceedsBudget() => new(
        "travel_advance_exceeds_budget",
        "advance_amount",
        "The advance cannot exceed the estimated budget.");
}
