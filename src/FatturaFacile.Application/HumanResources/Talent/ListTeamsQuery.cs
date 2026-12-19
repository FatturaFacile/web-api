// <copyright file="ListTeamsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Lists the teams of the company by name.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListTeamsQuery(GridRequest Grid) : IRequest<GridResult<TeamDto>>;
