// <copyright file="PreviewAccrualQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Computes the competence split of an amount without posting anything (Laravel "AccrualController@preview").
/// </summary>
public sealed record PreviewAccrualQuery : IQuery<AccrualCalculation>
{
    /// <summary>
    /// Gets the total amount.
    /// </summary>
    public decimal? TotalAmount { get; init; }

    /// <summary>
    /// Gets the first day of the competence.
    /// </summary>
    public DateOnly? CompetenceStartDate { get; init; }

    /// <summary>
    /// Gets the last day of the competence.
    /// </summary>
    public DateOnly? CompetenceEndDate { get; init; }

    /// <summary>
    /// Gets the direction: cost or revenue.
    /// </summary>
    public string? Direction { get; init; }

    /// <summary>
    /// Gets the accrual type, when stated instead of inferred.
    /// </summary>
    public string? AccrualType { get; init; }

    /// <summary>
    /// Gets the date of the document.
    /// </summary>
    public DateOnly? DocumentDate { get; init; }

    /// <summary>
    /// Gets the fiscal year the split is made for.
    /// </summary>
    public Guid? FiscalYearId { get; init; }

    /// <summary>
    /// Gets the year code to look the fiscal year up by.
    /// </summary>
    public int? Year { get; init; }

    /// <summary>
    /// Gets the cut-off date; the last day of the fiscal window when empty.
    /// </summary>
    public DateOnly? CutoffDate { get; init; }
}
