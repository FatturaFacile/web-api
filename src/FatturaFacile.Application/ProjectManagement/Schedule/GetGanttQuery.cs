// <copyright file="GetGanttQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Schedule;

/// <summary>Builds the Gantt chart of a project.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="BaselineId">The WBS baseline to compare with.</param>
public sealed record GetGanttQuery(Guid ProjectId, Guid? BaselineId = null) : IRequest<GanttDto>;
