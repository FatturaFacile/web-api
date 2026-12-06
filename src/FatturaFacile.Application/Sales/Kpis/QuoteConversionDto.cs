// <copyright file="QuoteConversionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Kpis;

/// <summary>
/// The conversion of the quotes dated in the period (superseded revisions left out).
/// </summary>
/// <param name="Quotes">The number of quotes.</param>
/// <param name="Accepted">The number of accepted quotes.</param>
/// <param name="Rejected">The number of rejected quotes.</param>
/// <param name="Expired">The number of expired quotes.</param>
/// <param name="Open">The number of quotes still open.</param>
/// <param name="ConvertedToOrder">The number of quotes converted into an order.</param>
/// <param name="QuotedNetValue">The net value of the quotes (two decimals).</param>
/// <param name="AcceptedNetValue">The net value of the accepted quotes (two decimals).</param>
/// <param name="ConversionRate">The accepted quotes over the decided ones in percent, or <see langword="null"/> when none is decided.</param>
/// <param name="OrderConversionRate">The share of the quotes converted into an order in percent, or <see langword="null"/> without quotes.</param>
public sealed record QuoteConversionDto(
    int Quotes,
    int Accepted,
    int Rejected,
    int Expired,
    int Open,
    int ConvertedToOrder,
    decimal QuotedNetValue,
    decimal AcceptedNetValue,
    decimal? ConversionRate,
    decimal? OrderConversionRate);
