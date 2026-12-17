// <copyright file="PortfolioResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.ProjectManagement.Portfolio;

/// <summary>A page of the portfolio with its figures.</summary>
/// <param name="Items">The page or the column values.</param>
/// <param name="Kpis">The figures of a page.</param>
public sealed record PortfolioResult(GridResult<PortfolioItemDto> Items, PortfolioKpisDto? Kpis);
