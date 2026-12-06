// <copyright file="ProcurementPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Procurement.Common;

/// <summary>
/// A closed period of days.
/// </summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record ProcurementPeriod(DateOnly From, DateOnly To)
{
    /// <summary>
    /// Resolves the period of a request: the start of the year to today when a bound is not given.
    /// </summary>
    /// <param name="input">The period as the client sent it.</param>
    /// <param name="today">Today in the calendar of the tenant.</param>
    /// <returns>The period.</returns>
    public static ProcurementPeriod Resolve(ProcurementPeriodInput input, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(input);
        var from = ProcurementInputs.StrictDay(input.From.Value) ?? new DateOnly(today.Year, 1, 1);
        var to = ProcurementInputs.StrictDay(input.To.Value) ?? today;
        return new ProcurementPeriod(from, to);
    }

    /// <summary>
    /// Writes the first day as "yyyy-MM-dd".
    /// </summary>
    /// <returns>The text.</returns>
    public string FromText() => From.ToString(ProcurementInputs.DayFormat, CultureInfo.InvariantCulture);

    /// <summary>
    /// Writes the last day as "yyyy-MM-dd".
    /// </summary>
    /// <returns>The text.</returns>
    public string ToText() => To.ToString(ProcurementInputs.DayFormat, CultureInfo.InvariantCulture);
}
