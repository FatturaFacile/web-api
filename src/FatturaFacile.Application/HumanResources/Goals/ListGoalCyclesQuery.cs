// <copyright file="ListGoalCyclesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Lists the goal cycles, newest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListGoalCyclesQuery(GridRequest Grid) : IRequest<GridResult<GoalCycleDto>>;
