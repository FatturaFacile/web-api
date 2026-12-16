// <copyright file="CurrencyFxRevaluationLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Currencies.Positions;
using FatturaFacile.Application.Currencies.Rates;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>A line of a revaluation (Laravel "FxRevaluationResource").</summary>
/// <param name="Id">The line.</param>
/// <param name="LineType">What the line values.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Reference">The reference.</param>
/// <param name="CurrencyBalance">The balance in the currency, four decimals.</param>
/// <param name="BookValue">The book value.</param>
/// <param name="ClosingRate">The closing rate, six decimals.</param>
/// <param name="RevaluedValue">The value at the closing rate.</param>
/// <param name="Difference">The difference.</param>
/// <param name="Result">Gain, loss or neutral.</param>
/// <param name="Treatment">What happens to the difference.</param>
public sealed record CurrencyFxRevaluationLineDto(
    Guid Id,
    string LineType,
    string Currency,
    string? Reference,
    string CurrencyBalance,
    string BookValue,
    string ClosingRate,
    string RevaluedValue,
    string Difference,
    string Result,
    string Treatment)
{
    /// <summary>Presents a stored line.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The resource.</returns>
    public static CurrencyFxRevaluationLineDto From(CurrencyFxRevaluationLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new CurrencyFxRevaluationLineDto(
            line.Id,
            line.LineType,
            line.Currency,
            line.Reference,
            CurrencyAmounts.Balance(line.CurrencyBalance),
            CurrencyAmounts.Money(line.BookValue),
            RateFormat.Text(line.ClosingRate),
            CurrencyAmounts.Money(line.RevaluedValue),
            CurrencyAmounts.Money(line.Difference),
            line.Result,
            line.Treatment);
    }
}
