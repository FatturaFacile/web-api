// <copyright file="TravelPerDiemDayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Travel;

/// <summary>The per-diem allowance of one day of a trip as returned to clients.</summary>
public sealed record TravelPerDiemDayDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the calendar day.</summary>
    public DateOnly Day { get; init; }

    /// <summary>Gets the hours away.</summary>
    public decimal HoursAway { get; init; }

    /// <summary>Gets the share of the daily amount the day counts for.</summary>
    public decimal DayFactor { get; init; }

    /// <summary>Gets a value indicating whether the breakfast is provided.</summary>
    public bool BreakfastProvided { get; init; }

    /// <summary>Gets a value indicating whether the lunch is provided.</summary>
    public bool LunchProvided { get; init; }

    /// <summary>Gets a value indicating whether the dinner is provided.</summary>
    public bool DinnerProvided { get; init; }

    /// <summary>Gets a value indicating whether the lodging is provided.</summary>
    public bool LodgingProvided { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the allowance before the deductions.</summary>
    public decimal GrossAmount { get; init; }

    /// <summary>Gets the deduction.</summary>
    public decimal DeductionAmount { get; init; }

    /// <summary>Gets the allowance after the deductions.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the tax-free part.</summary>
    public decimal TaxFreeAmount { get; init; }

    /// <summary>Gets the taxable part.</summary>
    public decimal TaxableAmount { get; init; }
}
