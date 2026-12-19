// <copyright file="FrontierOverviewWorkerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A worker residing in Italy with the regime and the figures of the year.</summary>
public sealed record FrontierOverviewWorkerDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the regime in force.</summary>
    public string Regime { get; init; } = string.Empty;

    /// <summary>Gets the regime the data point to.</summary>
    public string SuggestedRegime { get; init; } = string.Empty;

    /// <summary>Gets the anomalies as codes the UI translates.</summary>
    public IReadOnlyList<string> Issues { get; init; } = [];

    /// <summary>Gets the nights away from home in the year.</summary>
    public int NightsAway { get; init; }

    /// <summary>Gets the most nights the regime of the year allows.</summary>
    public int MaximumNightsAway { get; init; }

    /// <summary>Gets the number of payslips of the final runs of the year.</summary>
    public int PayslipCount { get; init; }

    /// <summary>Gets the gross salary of the final runs of the year, with two decimals.</summary>
    public string GrossSalary { get; init; } = "0.00";
}
