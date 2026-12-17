// <copyright file="ListPflTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Lists the project templates by name.</summary>
/// <param name="Grid">The paging, sorting and column filters.</param>
public sealed record ListPflTemplatesQuery(GridRequest Grid) : IRequest<GridResult<PflProjectDto>>;
