// <copyright file="TravelPerDiemRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Travel;

/// <summary>A row of the per-diem rate table as returned to clients.</summary>
public sealed record TravelPerDiemRateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the jurisdiction.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the scope.</summary>
    public string Scope { get; init; } = string.Empty;

    /// <summary>Gets the destination country.</summary>
    public string? Country { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the daily amount.</summary>
    public decimal DailyAmount { get; init; }

    /// <summary>Gets the tax-free daily amount.</summary>
    public decimal? TaxFreeDailyAmount { get; init; }

    /// <summary>Gets the lodging deduction in percent.</summary>
    public decimal LodgingDeductionPercent { get; init; }

    /// <summary>Gets the breakfast deduction in percent.</summary>
    public decimal BreakfastDeductionPercent { get; init; }

    /// <summary>Gets the meal deduction in percent.</summary>
    public decimal MealDeductionPercent { get; init; }

    /// <summary>Gets a value indicating whether every provided meal is deducted.</summary>
    public bool DeductEachMeal { get; init; }

    /// <summary>Gets the hours away that make a half day.</summary>
    public int HalfDayMinHours { get; init; }

    /// <summary>Gets the hours away that make a full day.</summary>
    public int FullDayMinHours { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
