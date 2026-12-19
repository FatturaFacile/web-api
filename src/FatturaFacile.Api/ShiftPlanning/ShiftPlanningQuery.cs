// <copyright file="ShiftPlanningQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Api.ShiftPlanning;

/// <summary>Reads and validates the query string shared by the shift planning lists: group_by, period_type, from, to and status.</summary>
/// <param name="From">The first day, or null.</param>
/// <param name="To">The last day, or null.</param>
/// <param name="Status">The swap status to keep, or null.</param>
/// <param name="PeriodType">The roster period type to keep, or null.</param>
/// <param name="GroupBy">The grouping of the roster matrix, or null.</param>
public sealed record ShiftPlanningQuery(DateOnly? From, DateOnly? To, string? Status, string? PeriodType = null, string? GroupBy = null)
{
    private const string DateFormat = "yyyy-MM-dd";

    /// <summary>Reads the query string.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The validated query.</returns>
    /// <exception cref="RequestValidationException">A value is not valid.</exception>
    public static ShiftPlanningQuery Read(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        var from = Day(query, "from", errors);
        var to = Day(query, "to", errors);
        if (from is { } first && to is { } last && last < first)
        {
            errors["to"] = ["The to field must be a date after or equal to from."];
        }

        OneOf(query, "group_by", ["employee", "role"], errors);
        OneOf(query, "period_type", RosterPeriodTypes.All, errors);
        OneOf(query, "status", RosterSwapStatuses.All, errors);
        return errors.Count > 0
            ? throw new RequestValidationException(errors)
            : new ShiftPlanningQuery(from, to, Text(query, "status"), Text(query, "period_type"), Text(query, "group_by"));
    }

    private static string? Text(IQueryCollection query, string key)
    {
        var raw = query[key].ToString();
        return raw.Length == 0 ? null : raw;
    }

    private static DateOnly? Day(IQueryCollection query, string key, Dictionary<string, IReadOnlyList<string>> errors)
    {
        var raw = query[key].ToString();
        if (raw.Length == 0)
        {
            return null;
        }

        if (DateOnly.TryParseExact(raw, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            return parsed;
        }

        errors[key] = ["The " + key + " field must match the format Y-m-d."];
        return null;
    }

    private static void OneOf(IQueryCollection query, string key, IReadOnlyList<string> allowed, Dictionary<string, IReadOnlyList<string>> errors)
    {
        var raw = query[key].ToString();
        if (raw.Length > 0 && !allowed.Contains(raw, StringComparer.Ordinal))
        {
            errors[key] = ["The selected " + key.Replace('_', ' ') + " is invalid."];
        }
    }
}
