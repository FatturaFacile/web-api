// <copyright file="ListGoalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Lists the goals with their key results, filtered by cycle, level, employee, team, parent or status.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="GoalCycleId">The cycle.</param>
/// <param name="Level">The level.</param>
/// <param name="EmployeeId">The employee.</param>
/// <param name="TeamId">The team.</param>
/// <param name="ParentGoalId">The parent goal.</param>
/// <param name="Status">The status.</param>
public sealed record ListGoalsQuery(GridRequest Grid, Guid? GoalCycleId, string? Level, Guid? EmployeeId, Guid? TeamId, Guid? ParentGoalId, string? Status) : IRequest<GridResult<GoalDto>>;
