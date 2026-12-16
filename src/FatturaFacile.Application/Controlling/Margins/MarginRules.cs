// <copyright file="MarginRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>The checks of the query string of the margin reports.</summary>
public static class MarginRules
{
    private static readonly string[] Directions = ["asc", "desc"];

    private static readonly string[] Formats = ["csv", "xlsx"];

    /// <summary>Checks the query string.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="filter">The query string.</param>
    public static void Check(ICollection<ValidationFailure> failures, MarginFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        var from = QueryRules.Date(failures, "date_from", filter.DateFrom);
        var to = QueryRules.Date(failures, "date_to", filter.DateTo);
        if (from is { } first && to is { } last && last < first)
        {
            ContractRules.Add(failures, "date_to", "The date to field must be a date after or equal to date from.");
        }

        CheckChoices(failures, filter);
        QueryRules.WholeNumber(failures, "page", filter.Page, required: false, 1, int.MaxValue);
        QueryRules.WholeNumber(failures, "per_page", filter.PerPage, required: false, 1, 500);
        if (filter.Sort is { Length: > 40 })
        {
            ContractRules.Add(failures, "sort", "The sort field must not be greater than 40 characters.");
        }

        CheckValues(failures, filter.Values);
        CheckDrill(failures, filter.DrillPath);
    }

    private static void CheckChoices(ICollection<ValidationFailure> failures, MarginFilter filter)
    {
        QueryRules.OneOf(failures, "margin_tier", filter.MarginTier, MarginContract.Tiers);
        QueryRules.OneOf(failures, "compare_mode", filter.CompareMode, MarginContract.CompareModes);
        QueryRules.OneOf(failures, "group_by", filter.GroupBy, MarginContract.Dimensions);
        QueryRules.OneOf(failures, "row_dimension", filter.RowDimension, MarginContract.Dimensions);
        QueryRules.OneOf(failures, "col_dimension", filter.ColDimension, MarginContract.Dimensions);
        QueryRules.OneOf(failures, "measure", filter.Measure, MarginContract.Measures);
        QueryRules.OneOf(failures, "direction", filter.Direction, Directions);
        QueryRules.OneOf(failures, "format", filter.Format, Formats);
    }

    private static void CheckValues(ICollection<ValidationFailure> failures, IReadOnlyDictionary<string, string> values)
    {
        foreach (var (column, value) in values)
        {
            CheckValue(failures, column, column, value);
        }
    }

    private static void CheckValue(ICollection<ValidationFailure> failures, string field, string column, string value)
    {
        if (string.Equals(column, "country_code", StringComparison.Ordinal))
        {
            if (value.Length != 2)
            {
                ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be 2 characters.");
            }
        }
        else if (string.Equals(column, "region_code", StringComparison.Ordinal) || string.Equals(column, "province_code", StringComparison.Ordinal))
        {
            if (value.Length > 16)
            {
                ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not be greater than 16 characters.");
            }
        }
        else
        {
            QueryRules.Uuid(failures, field, value);
        }
    }

    private static void CheckDrill(ICollection<ValidationFailure> failures, IReadOnlyList<MarginDrillStep> path)
    {
        if (path.Count > 8)
        {
            ContractRules.Add(failures, "drill_path", "The drill path field must not have more than 8 items.");
        }

        var geography = 0;
        for (var index = 0; index < path.Count; index++)
        {
            var step = path[index];
            var prefix = string.Create(CultureInfo.InvariantCulture, $"drill_path.{index}");
            if (step.Dimension is null || !MarginContract.Dimensions.Contains(step.Dimension, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, $"{prefix}.dimension", $"The selected {prefix}.dimension is invalid.");
            }
            else if (string.IsNullOrWhiteSpace(step.Value) || step.Value.Length > 64)
            {
                ContractRules.Add(failures, $"{prefix}.value", $"The {prefix}.value field is required and must not be greater than 64 characters.");
            }
            else
            {
                CheckValue(failures, $"{prefix}.value", MarginContract.Column(step.Dimension, geography), step.Value);
                geography += string.Equals(step.Dimension, MarginContract.Geography, StringComparison.Ordinal) ? 1 : 0;
            }
        }
    }
}
