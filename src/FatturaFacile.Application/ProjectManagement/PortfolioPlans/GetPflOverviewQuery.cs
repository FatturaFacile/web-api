// <copyright file="GetPflOverviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Reads the portfolio overview.</summary>
/// <param name="Grid">The paging, sorting and column filters.</param>
/// <param name="Status">The status filter.</param>
/// <param name="ProjectType">The type filter.</param>
/// <param name="Search">The text searched in name and code.</param>
public sealed record GetPflOverviewQuery(GridRequest Grid, string? Status, string? ProjectType, string? Search) : IRequest<PflOverviewResult>;
