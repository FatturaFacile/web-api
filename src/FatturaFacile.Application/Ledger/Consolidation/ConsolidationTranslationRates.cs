// <copyright file="ConsolidationTranslationRates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// The rates that translate the figures of a member into the group currency.
/// </summary>
/// <param name="Closing">The rate of the balance sheet accounts.</param>
/// <param name="Average">The rate of the income statement accounts.</param>
/// <param name="Historical">The rate of the equity accounts when the group fixed one.</param>
public sealed record ConsolidationTranslationRates(decimal Closing, decimal Average, decimal? Historical);
