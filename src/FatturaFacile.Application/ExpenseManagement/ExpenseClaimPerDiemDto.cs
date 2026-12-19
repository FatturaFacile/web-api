// <copyright file="ExpenseClaimPerDiemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>A per-diem allowance of an expense report.</summary>
public sealed record ExpenseClaimPerDiemDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the country.</summary>
    public string CountryCode { get; init; } = string.Empty;

    /// <summary>Gets the destination type.</summary>
    public string DestinationType { get; init; } = string.Empty;

    /// <summary>Gets the allowance method.</summary>
    public string AllowanceMethod { get; init; } = string.Empty;

    /// <summary>Gets the start of the trip.</summary>
    public DateTime TripStartAt { get; init; }

    /// <summary>Gets the end of the trip.</summary>
    public DateTime TripEndAt { get; init; }

    /// <summary>Gets the duration in hours.</summary>
    public decimal DurationHours { get; init; }

    /// <summary>Gets the days counted.</summary>
    public decimal DaysCount { get; init; }

    /// <summary>Gets the allowance of a day.</summary>
    public decimal AllowanceRatePerDay { get; init; }

    /// <summary>Gets the gross allowance.</summary>
    public decimal GrossAllowanceAmount { get; init; }

    /// <summary>Gets the tax-free limit of a day.</summary>
    public decimal DailyTaxFreeLimit { get; init; }

    /// <summary>Gets the tax-free part.</summary>
    public decimal TaxFreeAmount { get; init; }

    /// <summary>Gets the taxable excess.</summary>
    public decimal TaxableExcessAmount { get; init; }

    /// <summary>Gets the reduction for the meals and the lodging paid by others.</summary>
    public decimal MealsLodgingReductions { get; init; }

    /// <summary>Gets a value indicating whether the lodging is reimbursed apart.</summary>
    public bool LodgingReimbursed { get; init; }

    /// <summary>Gets a value indicating whether the meals are reimbursed apart.</summary>
    public bool MealsReimbursed { get; init; }

    /// <summary>Gets the warnings of the calculation.</summary>
    public IReadOnlyList<ExpensePerDiemWarning> Warnings { get; init; } = [];
}
