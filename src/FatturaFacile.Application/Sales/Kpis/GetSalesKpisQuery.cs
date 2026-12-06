// <copyright file="GetSalesKpisQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Kpis;

/// <summary>
/// Computes the sales indicators of a period ("GET /api/v1/sales/kpis", Laravel "SalesKpiRequest").
/// </summary>
public sealed record GetSalesKpisQuery : IQuery<SalesKpisDto>
{
    /// <summary>
    /// Gets the first day of the period (required).
    /// </summary>
    public Optional<DateOnly?> From { get; init; }

    /// <summary>
    /// Gets the last day of the period (required, not before the first day).
    /// </summary>
    public Optional<DateOnly?> To { get; init; }
}
