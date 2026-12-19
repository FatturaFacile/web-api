// <copyright file="ListGoalCheckInsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Lists the check-ins of a goal, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="GoalId">The goal.</param>
public sealed record ListGoalCheckInsQuery(GridRequest Grid, Guid GoalId) : IRequest<GridResult<GoalCheckInDto>>;
