// <copyright file="AttExportRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validation shared by the three inspection exports.</summary>
public static class AttExportRules
{
    /// <summary>Checks a period of days and the format.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="format">The format.</param>
    public static void CheckPeriod(ICollection<ValidationFailure> failures, DateOnly? from, DateOnly? to, string? format)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (from is null)
        {
            ContractRules.Add(failures, "from", "The from field is required.");
        }

        if (to is null)
        {
            ContractRules.Add(failures, "to", "The to field is required.");
        }

        if (from is { } start && to is { } end && end < start)
        {
            ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
        }

        CheckFormat(failures, format);
    }

    /// <summary>Checks the format of the file.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="format">The format, null for the default.</param>
    public static void CheckFormat(ICollection<ValidationFailure> failures, string? format)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (format is not null && !AttReportKinds.Formats.Contains(format, StringComparer.Ordinal))
        {
            ContractRules.Add(failures, "format", "The selected format is invalid.");
        }
    }

    /// <summary>Reads a month written "yyyy-MM".</summary>
    /// <param name="text">The text.</param>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <returns>True when the text is a month.</returns>
    public static bool TryMonth(string? text, out int year, out int month)
    {
        year = 0;
        month = 0;
        if (text is not { Length: 7 } value || value[4] != '-')
        {
            return false;
        }

        var parsed = int.TryParse(value.AsSpan(0, 4), NumberStyles.None, CultureInfo.InvariantCulture, out year)
            && int.TryParse(value.AsSpan(5, 2), NumberStyles.None, CultureInfo.InvariantCulture, out month);
        return parsed && month is >= 1 and <= 12 && year > 0;
    }
}
