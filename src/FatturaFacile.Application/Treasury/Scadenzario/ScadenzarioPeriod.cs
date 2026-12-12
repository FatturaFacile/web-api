// <copyright file="ScadenzarioPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;

namespace FatturaFacile.Application.Treasury.Scadenzario;

/// <summary>The period of a scadenzario.</summary>
public static class ScadenzarioPeriod
{
    /// <summary>The days before today read by default.</summary>
    public const int PastDays = 30;

    /// <summary>The days after today read by default.</summary>
    public const int FutureDays = 60;

    /// <summary>The longest period.</summary>
    public const int MaxDays = 400;

    /// <summary>Reads the period of a query.</summary>
    /// <param name="query">The query.</param>
    /// <param name="today">Today.</param>
    /// <returns>The first and last day.</returns>
    public static (DateOnly From, DateOnly To) Of(GetScadenzarioQuery query, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(query);
        return (
            IsoDate.TryParse(query.From, out var from) ? from : today.AddDays(-PastDays),
            IsoDate.TryParse(query.To, out var to) ? to : today.AddDays(FutureDays));
    }
}
