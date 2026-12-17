// <copyright file="GetCriticalPathQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Schedule;

/// <summary>Computes the critical path of the tasks of a project.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record GetCriticalPathQuery(Guid ProjectId) : IRequest<CriticalPathDto>;
