// <copyright file="CmmsReportRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>The input rules and the period of the reports.</summary>
public static class CmmsReportRules
{
    private const int DefaultDays = 90;

    /// <summary>Checks the parameters.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="scope">The parameters.</param>
    public static void Check(ICollection<ValidationFailure> failures, CmmsReportScope scope)
    {
        ArgumentNullException.ThrowIfNull(scope);
        var from = Day(scope.From);
        var to = Day(scope.To);
        if (!string.IsNullOrEmpty(scope.From) && from is null)
        {
            ContractRules.Add(failures, "from", "The from field must be a valid date.");
        }

        if (!string.IsNullOrEmpty(scope.To) && to is null)
        {
            ContractRules.Add(failures, "to", "The to field must be a valid date.");
        }

        if (from > to)
        {
            ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
        }

        if (!string.IsNullOrEmpty(scope.AssetId) && !Guid.TryParse(scope.AssetId, out _))
        {
            ContractRules.Add(failures, "asset_id", "The selected asset is invalid.");
        }
    }

    /// <summary>Gets the period of the parameters.</summary>
    /// <param name="scope">The checked parameters.</param>
    /// <param name="now">The current UTC time.</param>
    /// <returns>The period.</returns>
    public static (DateTime From, DateTime To) Period(CmmsReportScope scope, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(scope);
        var end = Day(scope.To) is { } to ? to.AddDays(1).AddTicks(-1) : now;
        var start = Day(scope.From) ?? end.AddDays(-DefaultDays).Date;
        return (DateTime.SpecifyKind(start, DateTimeKind.Utc), DateTime.SpecifyKind(end, DateTimeKind.Utc));
    }

    private static DateTime? Day(string? text) =>
        DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var parsed) && parsed.Year is > 1900 and < 9000
            ? parsed.Date
            : null;
}
