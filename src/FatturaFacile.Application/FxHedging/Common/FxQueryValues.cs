// <copyright file="FxQueryValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.FxHedging.Common;

/// <summary>Reads and checks the values of a query string: the day, the horizon and the currencies of the exposure and sensitivity reports.</summary>
public static class FxQueryValues
{
    /// <summary>The first month count of a horizon.</summary>
    public const int MinHorizon = 1;

    /// <summary>The last month count of a horizon.</summary>
    public const int MaxHorizon = 36;

    /// <summary>The default horizon in months.</summary>
    public const int DefaultHorizon = 12;

    /// <summary>Reads a day.</summary>
    /// <param name="raw">The text of the query string.</param>
    /// <returns>The day, or <see langword="null"/> when the text is blank or not a date.</returns>
    public static DateOnly? Day(string? raw) =>
        !string.IsNullOrWhiteSpace(raw) && DateOnly.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    /// <summary>Reads a decimal number.</summary>
    /// <param name="raw">The text of the query string.</param>
    /// <returns>The number, or <see langword="null"/> when the text is blank or not numeric.</returns>
    public static decimal? Number(string? raw) =>
        !string.IsNullOrWhiteSpace(raw) && decimal.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null;

    /// <summary>Reads a horizon in months.</summary>
    /// <param name="raw">The text of the query string.</param>
    /// <returns>The months, or the default one when the text is blank or not a whole number.</returns>
    public static int Horizon(string? raw) =>
        !string.IsNullOrWhiteSpace(raw) && int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var months) ? months : DefaultHorizon;

    /// <summary>Checks the day and the horizon every report takes.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="asOf">The day, as sent.</param>
    /// <param name="horizon">The horizon, as sent.</param>
    public static void CheckPeriod(ICollection<ValidationFailure> failures, string? asOf, string? horizon)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (!string.IsNullOrWhiteSpace(asOf) && Day(asOf) is null)
        {
            ContractRules.Add(failures, "as_of", "The as of field must be a valid date.");
        }

        if (string.IsNullOrWhiteSpace(horizon))
        {
            return;
        }

        if (!int.TryParse(horizon, NumberStyles.Integer, CultureInfo.InvariantCulture, out var months))
        {
            ContractRules.Add(failures, "horizon_months", "The horizon months field must be an integer.");
        }
        else if (months < MinHorizon)
        {
            ContractRules.Add(failures, "horizon_months", "The horizon months field must be at least 1.");
        }
        else if (months > MaxHorizon)
        {
            ContractRules.Add(failures, "horizon_months", "The horizon months field must not be greater than 36.");
        }
    }
}
