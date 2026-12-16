// <copyright file="ReportScope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>The typed filters of a report.</summary>
/// <param name="From">The first posting date.</param>
/// <param name="To">The last posting date.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProfitCenterId">The profit center.</param>
/// <param name="CenterId">The center the comparison is limited to.</param>
/// <param name="ProjectId">The project.</param>
/// <param name="ProductLineId">The product line.</param>
/// <param name="IncludeDescendants">Whether the filtered centers bring their descendants.</param>
/// <param name="GroupBy">The dimension of the breakdown.</param>
public sealed record ReportScope(
    DateOnly? From,
    DateOnly? To,
    Guid? CostCenterId,
    Guid? ProfitCenterId,
    Guid? CenterId,
    Guid? ProjectId,
    Guid? ProductLineId,
    bool IncludeDescendants,
    string? GroupBy)
{
    /// <summary>The format of a date in the query string.</summary>
    public const string DateFormat = "yyyy-MM-dd";

    /// <summary>Reads the filters of an accepted query string.</summary>
    /// <param name="filter">The filters.</param>
    /// <returns>The typed filters.</returns>
    public static ReportScope Of(ReportFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return new ReportScope(
            Date(filter.From),
            Date(filter.To),
            Identifier(filter.CostCenterId),
            Identifier(filter.ProfitCenterId),
            Identifier(filter.CenterId),
            Identifier(filter.ProjectId),
            Identifier(filter.ProductLineId),
            filter.IncludeDescendants is { } flag && (string.Equals(flag, "1", StringComparison.Ordinal) || string.Equals(flag, "true", StringComparison.OrdinalIgnoreCase)),
            filter.GroupBy);
    }

    private static DateOnly? Date(string? text) =>
        text is not null && DateOnly.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;

    private static Guid? Identifier(string? text) =>
        text is not null && Guid.TryParse(text, CultureInfo.InvariantCulture, out var id) ? id : null;
}
