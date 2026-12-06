// <copyright file="BalanceLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// A line of a balance check: only its amounts, currency and rate count.
/// </summary>
/// <param name="Debit">The debit.</param>
/// <param name="Credit">The credit.</param>
/// <param name="ExchangeRate">The exchange rate the line states, if any.</param>
/// <param name="Currency">The currency of the line, if any.</param>
public sealed record BalanceLine(decimal Debit, decimal Credit, decimal? ExchangeRate, string? Currency);
