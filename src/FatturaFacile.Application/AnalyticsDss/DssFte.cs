// <copyright file="DssFte.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Full time equivalents of a period.</summary>
/// <param name="Fte">The equivalents.</param>
/// <param name="AnnualCostPerFte">The annualized labour cost of one of them.</param>
public sealed record DssFte(decimal Fte, decimal AnnualCostPerFte);
