// <copyright file="ReportFilterRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>The rules of the query string of the two reports (Laravel "ReportQueryRequest").</summary>
public static class ReportFilterRules
{
    /// <summary>The dimensions a breakdown can group by.</summary>
    public static readonly IReadOnlyList<string> GroupDimensions = ["cost_center", "profit_center", "project", "product_line"];

    /// <summary>The formats a report can be rendered in.</summary>
    public static readonly IReadOnlyList<string> Formats = ["json", "csv"];

    private static readonly string[] Flags = ["1", "0", "true", "false"];

    /// <summary>Checks the filters that need no database.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="filter">The filters.</param>
    public static void Check(ICollection<ValidationFailure> failures, ReportFilter filter)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(filter);
        var from = CheckDate(failures, "from", filter.From);
        var to = CheckDate(failures, "to", filter.To);
        if (from is { } first && to is { } last && last < first)
        {
            ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
        }

        CheckUuid(failures, "cost_center_id", filter.CostCenterId);
        CheckUuid(failures, "profit_center_id", filter.ProfitCenterId);
        CheckUuid(failures, "center_id", filter.CenterId);
        CheckUuid(failures, "project_id", filter.ProjectId);
        CheckUuid(failures, "product_line_id", filter.ProductLineId);
        if (filter.IncludeDescendants is { } flag && !Flags.Contains(flag, StringComparer.OrdinalIgnoreCase))
        {
            ContractRules.Add(failures, "include_descendants", "The include descendants field must be true or false.");
        }

        ContractRules.OneOf(failures, "group_by", new Optional<string?>(filter.GroupBy), Presence.Optional, GroupDimensions);
        ContractRules.OneOf(failures, "format", new Optional<string?>(filter.Format), Presence.Optional, Formats);
    }

    /// <summary>Checks that the centers exist.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="filter">The filters.</param>
    /// <param name="lookups">The database checks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public static Task CheckLookupsAsync(ICollection<ValidationFailure> failures, ReportFilter filter, CenterLookups lookups, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(filter);
        ArgumentNullException.ThrowIfNull(lookups);
        return CheckLookupsCoreAsync(failures, filter, lookups, cancellationToken);
    }

    private static async Task CheckLookupsCoreAsync(ICollection<ValidationFailure> failures, ReportFilter filter, CenterLookups lookups, CancellationToken cancellationToken)
    {
        foreach (var (field, value) in new[] { ("cost_center_id", filter.CostCenterId), ("profit_center_id", filter.ProfitCenterId), ("center_id", filter.CenterId) })
        {
            if (value is not null && Guid.TryParse(value, CultureInfo.InvariantCulture, out var id) && !await lookups.ExistsAsync(id, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
            }
        }
    }

    private static DateOnly? CheckDate(ICollection<ValidationFailure> failures, string field, string? text)
    {
        if (text is null)
        {
            return null;
        }

        if (DateOnly.TryParseExact(text, ReportScope.DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return date;
        }

        ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid date.");
        return null;
    }

    private static void CheckUuid(ICollection<ValidationFailure> failures, string field, string? text)
    {
        if (text is not null && !Guid.TryParse(text, CultureInfo.InvariantCulture, out _))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid UUID.");
        }
    }
}
