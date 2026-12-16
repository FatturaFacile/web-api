// <copyright file="GetSecuritiesOverviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Gets the KPIs of the portfolio: market value, accrued coupon (rateo), unrealised result and yield.</summary>
public sealed record GetSecuritiesOverviewQuery : IQuery<SecuritiesOverviewDto>
{
    /// <summary>Gets the day of the conversion rates, as sent; absent is today.</summary>
    public string? AsOf { get; init; }
}
