// <copyright file="GetPortfolioQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Portfolio;

/// <summary>Reads the portfolio overview.</summary>
/// <param name="Grid">The page.</param>
/// <param name="Filter">The filters.</param>
public sealed record GetPortfolioQuery(GridRequest Grid, PortfolioFilter Filter) : IRequest<PortfolioResult>;
