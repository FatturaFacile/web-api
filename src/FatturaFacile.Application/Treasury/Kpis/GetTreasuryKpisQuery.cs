// <copyright file="GetTreasuryKpisQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Kpis;

/// <summary>
/// Computes the treasury KPIs of one currency at a day. The values are the raw query strings, so the validator can answer like the
/// Laravel request validation.
/// </summary>
/// <param name="AsOfDate">The day, today when left out.</param>
/// <param name="PeriodDays">The days of the period that ends on the day, 365 when left out.</param>
/// <param name="Currency">The currency, the accounting currency of the tenant when left out.</param>
public sealed record GetTreasuryKpisQuery(string? AsOfDate, string? PeriodDays, string? Currency) : IQuery<TreasuryKpisDto>
{
    /// <summary>The days of the period when none are asked for.</summary>
    public const int DefaultPeriodDays = 365;

    /// <summary>The fewest days of a period.</summary>
    public const int MinPeriodDays = 7;

    /// <summary>The most days of a period.</summary>
    public const int MaxPeriodDays = 730;
}
