// <copyright file="PortfolioCardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Dashboard;

/// <summary>A KPI card.</summary>
/// <param name="Count">The number of effects.</param>
/// <param name="Amount">Their amount.</param>
public sealed record PortfolioCardDto(int Count, decimal Amount);
