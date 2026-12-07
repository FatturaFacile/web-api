// <copyright file="ReportDimensions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// The analysis dimensions the dimension report can group by.
/// </summary>
public static class ReportDimensions
{
    /// <summary>
    /// The cost center.
    /// </summary>
    public const string CostCenter = "cost_center";

    /// <summary>
    /// The profit center.
    /// </summary>
    public const string ProfitCenter = "profit_center";

    /// <summary>
    /// The project.
    /// </summary>
    public const string Project = "project";

    /// <summary>
    /// Gets the dimensions.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [CostCenter, ProfitCenter, Project];

    /// <summary>
    /// Tells whether a value is a dimension.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for one of the three dimensions.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
