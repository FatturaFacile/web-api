// <copyright file="RevaluedLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>A position valued at the closing rate.</summary>
/// <param name="LineType">What the position is.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Reference">The reference of the position.</param>
/// <param name="AccountId">The account the difference is posted on.</param>
/// <param name="CurrencyBalance">The balance in the currency.</param>
/// <param name="BookValue">The book value.</param>
/// <param name="ClosingRate">The closing rate.</param>
/// <param name="RevaluedValue">The value at the closing rate.</param>
/// <param name="Difference">The revalued value minus the book value.</param>
/// <param name="Result">Gain, loss or neutral.</param>
/// <param name="Treatment">What happens to the difference.</param>
public sealed record RevaluedLine(
    string LineType,
    string Currency,
    string? Reference,
    Guid? AccountId,
    decimal CurrencyBalance,
    decimal BookValue,
    decimal ClosingRate,
    decimal RevaluedValue,
    decimal Difference,
    string Result,
    string Treatment);
