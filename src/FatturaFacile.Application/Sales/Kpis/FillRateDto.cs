// <copyright file="FillRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Kpis;

/// <summary>
/// The fill rate of the orders dated in the period (drafts, cancelled and rejected orders left out).
/// </summary>
/// <param name="Orders">The number of orders.</param>
/// <param name="Lines">The number of order lines.</param>
/// <param name="LinesFullyDelivered">The number of lines delivered in full.</param>
/// <param name="LineFillRate">The share of lines delivered in full in percent (two decimals), or <see langword="null"/> without lines.</param>
/// <param name="QuantityOrdered">The ordered quantity (four decimals).</param>
/// <param name="QuantityDelivered">The delivered quantity, capped at the ordered one for each line (four decimals).</param>
/// <param name="QuantityFillRate">The share of the ordered quantity delivered in percent (two decimals), or <see langword="null"/> without quantity.</param>
public sealed record FillRateDto(
    int Orders,
    int Lines,
    int LinesFullyDelivered,
    decimal? LineFillRate,
    decimal QuantityOrdered,
    decimal QuantityDelivered,
    decimal? QuantityFillRate);
