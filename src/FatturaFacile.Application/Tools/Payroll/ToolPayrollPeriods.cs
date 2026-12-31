// <copyright file="ToolPayrollPeriods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Payroll;

/// <summary>What the gross amount of a payroll tool stands for.</summary>
public static class ToolPayrollPeriods
{
    /// <summary>One salary instalment.</summary>
    public const string Month = "month";

    /// <summary>The whole year.</summary>
    public const string Year = "year";

    /// <summary>Tells whether a period is offered.</summary>
    /// <param name="period">The period.</param>
    /// <returns>Whether it is accepted.</returns>
    public static bool IsKnown(string? period) =>
        string.Equals(period, Month, StringComparison.Ordinal) || string.Equals(period, Year, StringComparison.Ordinal);
}
