// <copyright file="FrontierCompensationRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The cantonal compensation data of a municipality of residence.</summary>
public sealed record FrontierCompensationRowDto
{
    /// <summary>Gets the ISTAT code.</summary>
    public string IstatCode { get; init; } = string.Empty;

    /// <summary>Gets the name of the municipality.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the province.</summary>
    public string? Province { get; init; }

    /// <summary>Gets the number of workers.</summary>
    public int WorkersCount { get; init; }

    /// <summary>Gets the days worked in Switzerland.</summary>
    public double DaysWorkedCh { get; init; }

    /// <summary>Gets the gross pay in CHF.</summary>
    public string GrossChf { get; init; } = "0.00";

    /// <summary>Gets the withholding tax in CHF.</summary>
    public string WithholdingTaxChf { get; init; } = "0.00";
}
