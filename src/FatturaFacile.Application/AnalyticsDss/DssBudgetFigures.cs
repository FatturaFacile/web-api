// <copyright file="DssBudgetFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The ledger budget of a period.</summary>
/// <param name="Revenue">The planned revenue.</param>
/// <param name="Cogs">The planned cost of goods sold.</param>
/// <param name="Opex">The planned operating expense.</param>
/// <param name="Depreciation">The planned depreciation.</param>
/// <param name="Found">Whether any budget line was found.</param>
public sealed record DssBudgetFigures(decimal Revenue, decimal Cogs, decimal Opex, decimal Depreciation, bool Found);
