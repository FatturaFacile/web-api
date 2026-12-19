// <copyright file="SavePerDiemRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Travel;

/// <summary>Creates a row of the per-diem rate table, or replaces the one with the given identifier.</summary>
public sealed record SavePerDiemRateCommand : ICommand<TravelPerDiemRateDto>, ITransactionalRequest
{
    /// <summary>Gets the rate to replace, or null to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the jurisdiction (IT or CH).</summary>
    public string? Jurisdiction { get; init; }

    /// <summary>Gets the year.</summary>
    public int? Year { get; init; }

    /// <summary>Gets the scope (domestic or abroad).</summary>
    public string? Scope { get; init; }

    /// <summary>Gets the destination country, stored in capitals.</summary>
    public string? Country { get; init; }

    /// <summary>Gets the currency (EUR or CHF).</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the daily amount.</summary>
    public decimal? DailyAmount { get; init; }

    /// <summary>Gets the tax-free daily amount.</summary>
    public decimal? TaxFreeDailyAmount { get; init; }

    /// <summary>Gets the lodging deduction in percent.</summary>
    public decimal? LodgingDeductionPercent { get; init; }

    /// <summary>Gets the breakfast deduction in percent.</summary>
    public decimal? BreakfastDeductionPercent { get; init; }

    /// <summary>Gets the meal deduction in percent.</summary>
    public decimal? MealDeductionPercent { get; init; }

    /// <summary>Gets a value indicating whether every provided meal is deducted.</summary>
    public bool? DeductEachMeal { get; init; }

    /// <summary>Gets the hours away that make a half day.</summary>
    public int? HalfDayMinHours { get; init; }

    /// <summary>Gets the hours away that make a full day.</summary>
    public int? FullDayMinHours { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
