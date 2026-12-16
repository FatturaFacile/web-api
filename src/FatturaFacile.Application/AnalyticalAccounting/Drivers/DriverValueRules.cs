// <copyright file="DriverValueRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>The rules of the form of the values of a driver (Laravel "DriverValuesRequest").</summary>
public static class DriverValueRules
{
    private const decimal MaxValue = 99_999_999_999_999m;
    private const int PeriodLength = 7;
    private const int PeriodSeparator = 4;
    private const int MaxMonth = 12;

    /// <summary>Checks that a text is a month written as "yyyy-MM" (the month from 01 to 12).</summary>
    /// <param name="value">The text.</param>
    /// <returns>True when the text is a valid month.</returns>
    public static bool IsPeriod(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.Length == PeriodLength
            && value[PeriodSeparator] == '-'
            && value.Where((_, index) => index != PeriodSeparator).All(char.IsAsciiDigit)
            && int.Parse(value.AsSpan(PeriodSeparator + 1), NumberStyles.None, CultureInfo.InvariantCulture) is >= 1 and <= MaxMonth;
    }

    /// <summary>Checks the fields that need no database.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, SaveDriverValuesCommand body)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        if (string.IsNullOrEmpty(body.PeriodKey.Value))
        {
            ContractRules.Add(failures, "period_key", "The period key field is required.");
        }
        else if (!IsPeriod(body.PeriodKey.Value))
        {
            ContractRules.Add(failures, "period_key", "The period key field format is invalid.");
        }

        if (!body.Values.HasValue || body.Values.Value is null)
        {
            ContractRules.Add(failures, "values", "The values field is required.");
            return;
        }

        if (body.Values.Value.Count == 0)
        {
            ContractRules.Add(failures, "values", "The values field must have at least 1 items.");
        }

        for (var index = 0; index < body.Values.Value.Count; index++)
        {
            var key = "values." + index.ToString(CultureInfo.InvariantCulture);
            var row = body.Values.Value[index];
            if (row.AnalyticalCenterId is null)
            {
                ContractRules.Add(failures, key + ".analytical_center_id", $"The {ContractRules.Label(key)}.analytical center id field is required.");
            }

            ContractRules.Amount(failures, key + ".value", new Optional<decimal?>(row.Value), Presence.Required, 0m, MaxValue);
        }
    }

    /// <summary>Checks that the centers exist.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="lookups">The database checks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public static Task CheckLookupsAsync(ICollection<ValidationFailure> failures, SaveDriverValuesCommand body, CenterLookups lookups, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(lookups);
        return CheckCentersAsync(failures, body, lookups, cancellationToken);
    }

    private static async Task CheckCentersAsync(ICollection<ValidationFailure> failures, SaveDriverValuesCommand body, CenterLookups lookups, CancellationToken cancellationToken)
    {
        if (body.Values.Value is not { } rows)
        {
            return;
        }

        var known = new Dictionary<Guid, bool>();
        for (var index = 0; index < rows.Count; index++)
        {
            if (rows[index].AnalyticalCenterId is not { } center)
            {
                continue;
            }

            if (!known.TryGetValue(center, out var exists))
            {
                exists = await lookups.ExistsAsync(center, cancellationToken).ConfigureAwait(false);
                known[center] = exists;
            }

            if (!exists)
            {
                var key = "values." + index.ToString(CultureInfo.InvariantCulture) + ".analytical_center_id";
                ContractRules.Add(failures, key, $"The selected {ContractRules.Label(key)} is invalid.");
            }
        }
    }
}
