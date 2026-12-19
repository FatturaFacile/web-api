// <copyright file="FrontierCompensationTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The totals of the cantonal compensation data.</summary>
public sealed record FrontierCompensationTotalsDto
{
    /// <summary>Gets the number of workers.</summary>
    public int WorkersCount { get; init; }

    /// <summary>Gets the days worked in Switzerland.</summary>
    public double DaysWorkedCh { get; init; }

    /// <summary>Gets the gross pay in CHF.</summary>
    public string GrossChf { get; init; } = "0.00";

    /// <summary>Gets the withholding tax in CHF.</summary>
    public string WithholdingTaxChf { get; init; } = "0.00";

    /// <summary>Gets the number of workers without a municipality of residence.</summary>
    public int UnassignedWorkers { get; init; }
}
