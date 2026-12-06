// <copyright file="YearEndClosingResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// The outcome of posting the closing entry of a year.
/// </summary>
/// <param name="Journal">The closing entry, or <see langword="null"/> when the year had nothing to close.</param>
/// <param name="NetIncome">The result of the year: positive for a profit, negative for a loss.</param>
public sealed record YearEndClosingResult(YearEndJournal? Journal, decimal NetIncome);
