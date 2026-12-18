// <copyright file="FinancialBreach.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>A threshold breached by a node.</summary>
/// <param name="Metric">The metric: cpi, spi or absorption.</param>
/// <param name="Value">The value.</param>
/// <param name="Threshold">The threshold.</param>
/// <param name="Severity">The severity: warning or critical.</param>
public sealed record FinancialBreach(string Metric, decimal Value, decimal Threshold, string Severity);
