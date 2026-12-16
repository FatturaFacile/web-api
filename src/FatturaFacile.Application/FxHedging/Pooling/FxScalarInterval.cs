// <copyright file="FxScalarInterval.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>An interval between two movements of the scalar statement; its number is the balance times the days over 100.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Days">The days of the interval under the day count convention.</param>
/// <param name="Balance">The balance of the interval.</param>
/// <param name="Numbers">The number of the interval, signed like the balance.</param>
/// <param name="Side">"credit", "debit" or "none".</param>
public sealed record FxScalarInterval(DateOnly From, DateOnly To, int Days, decimal Balance, decimal Numbers, string Side);
