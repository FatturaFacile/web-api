// <copyright file="GanttLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Schedule;

/// <summary>A predecessor of a Gantt bar.</summary>
/// <param name="Id">The link.</param>
/// <param name="PredecessorTaskId">The predecessor.</param>
/// <param name="Type">The type of link.</param>
/// <param name="LagDays">The lag in days.</param>
public sealed record GanttLinkDto(Guid Id, Guid PredecessorTaskId, string Type, int LagDays);
