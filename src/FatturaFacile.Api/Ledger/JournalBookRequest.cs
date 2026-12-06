// <copyright file="JournalBookRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// Reads the query string of the libro giornale export (Laravel "JournalBookController@export"): "fiscal_year_id" (UUID), "from" and
/// "to" (Y-m-d).
/// </summary>
public static class JournalBookRequest
{
    private const string DateFormat = "yyyy-MM-dd";

    /// <summary>
    /// Builds the export query.
    /// </summary>
    /// <param name="fiscalYearId">The "fiscal_year_id" value.</param>
    /// <param name="from">The "from" value.</param>
    /// <param name="to">The "to" value.</param>
    /// <returns>The query; the missing year and the order of the dates are checked by its validator.</returns>
    /// <exception cref="RequestValidationException">A value is not a UUID or a date.</exception>
    public static ExportJournalBookQuery Read(string? fiscalYearId, string? from, string? to)
    {
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        Guid? year = null;
        if (!string.IsNullOrWhiteSpace(fiscalYearId))
        {
            if (Guid.TryParseExact(fiscalYearId.Trim(), "D", out var parsed))
            {
                year = parsed;
            }
            else
            {
                errors["fiscal_year_id"] = ["The fiscal year id field must be a valid UUID."];
            }
        }

        var start = Date(from, "from", errors);
        var end = Date(to, "to", errors);
        return errors.Count > 0
            ? throw new RequestValidationException(errors)
            : new ExportJournalBookQuery { FiscalYearId = year, From = start, To = end };
    }

    private static DateOnly? Date(string? value, string name, Dictionary<string, IReadOnlyList<string>> errors)
    {
        DateOnly? result = null;
        if (!string.IsNullOrWhiteSpace(value))
        {
            if (DateOnly.TryParseExact(value.Trim(), DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
            {
                result = parsed;
            }
            else
            {
                errors[name] = [$"The {name} field must match the format Y-m-d."];
            }
        }

        return result;
    }
}
