// <copyright file="FrontierCompensationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The data of the cantonal financial compensation: workers, days worked in Switzerland, gross pay and withholding tax by municipality of residence.</summary>
public sealed record FrontierCompensationDto
{
    /// <summary>Gets the calendar year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the regime filter: old, new or all.</summary>
    public string Regime { get; init; } = "old";

    /// <summary>Gets the municipalities, by ISTAT code.</summary>
    public IReadOnlyList<FrontierCompensationRowDto> Rows { get; init; } = [];

    /// <summary>Gets the totals.</summary>
    public FrontierCompensationTotalsDto Totals { get; init; } = new();
}
