// <copyright file="PreviewPerDiemQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Calculates the per-diem allowance of a trip before it is claimed.</summary>
public sealed record PreviewPerDiemQuery : IQuery<ExpensePerDiemPreviewDto>
{
    /// <summary>Gets the destination country (two letters).</summary>
    public string? CountryCode { get; init; }

    /// <summary>Gets the destination (municipality, domestic or international).</summary>
    public string? DestinationType { get; init; }

    /// <summary>Gets the allowance method (flat_rate, mixed or analytic).</summary>
    public string? AllowanceMethod { get; init; }

    /// <summary>Gets the start of the trip.</summary>
    public DateTime? TripStartAt { get; init; }

    /// <summary>Gets the end of the trip.</summary>
    public DateTime? TripEndAt { get; init; }

    /// <summary>Gets the rate per day; the default rate of the jurisdiction when not sent.</summary>
    public decimal? AllowanceRatePerDay { get; init; }

    /// <summary>Gets a value indicating whether the lodging is reimbursed.</summary>
    public bool? LodgingReimbursed { get; init; }

    /// <summary>Gets a value indicating whether the meals are reimbursed.</summary>
    public bool? MealsReimbursed { get; init; }
}
