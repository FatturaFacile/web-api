// <copyright file="GetEmployeeGoalProgressQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Reads the weighted average progress of the active and completed goals of an employee, optionally of one cycle.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="GoalCycleId">The cycle, or null for all of them.</param>
public sealed record GetEmployeeGoalProgressQuery(Guid EmployeeId, Guid? GoalCycleId) : IRequest<GoalProgressDto>;
