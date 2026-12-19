// <copyright file="ExpenseAciRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>A cost-per-kilometre rate of a vehicle as returned to clients.</summary>
public sealed record ExpenseAciRateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the source table.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the code of the vehicle.</summary>
    public string VehicleCode { get; init; } = string.Empty;

    /// <summary>Gets the make and model.</summary>
    public string MakeModel { get; init; } = string.Empty;

    /// <summary>Gets the fuel.</summary>
    public string? Fuel { get; init; }

    /// <summary>Gets the class of the vehicle.</summary>
    public string? VehicleClass { get; init; }

    /// <summary>Gets the yearly kilometres bracket.</summary>
    public int AnnualKmBracket { get; init; }

    /// <summary>Gets the cost per kilometre.</summary>
    public decimal RatePerKm { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the label of the period of the table.</summary>
    public string RatePeriod { get; init; } = string.Empty;

    /// <summary>Gets the first day the rate applies.</summary>
    public DateOnly ValidFrom { get; init; }

    /// <summary>Gets the last day the rate applies.</summary>
    public DateOnly? ValidTo { get; init; }
}
