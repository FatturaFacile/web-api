// <copyright file="GetGanttQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Schedule;

/// <summary>Builds the Gantt chart of a project.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record GetGanttQuery(Guid ProjectId) : IRequest<GanttDto>;
