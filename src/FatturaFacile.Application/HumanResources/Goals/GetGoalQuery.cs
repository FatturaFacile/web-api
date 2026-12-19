// <copyright file="GetGoalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Reads a goal with its key results, check-ins, parent and child goals.</summary>
/// <param name="Id">The goal.</param>
public sealed record GetGoalQuery(Guid Id) : IRequest<GoalDetailDto>;
