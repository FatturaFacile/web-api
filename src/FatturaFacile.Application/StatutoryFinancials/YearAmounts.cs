// <copyright file="YearAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The exact leaves of a year.</summary>
/// <param name="Classification">The classification.</param>
/// <param name="Balance">The balance sheet leaves, with the result of the year.</param>
/// <param name="Income">The income statement leaves of the method.</param>
public sealed record YearAmounts(ClassificationResult Classification, IReadOnlyDictionary<string, decimal> Balance, IReadOnlyDictionary<string, decimal> Income);
