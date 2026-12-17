// <copyright file="GetMrpGanttQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MrpPlanning.Schedule;

/// <summary>Reads the Gantt of a run.</summary>
/// <param name="RunId">The run.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="WorkCenterIds">The work centers, all when empty.</param>
public sealed record GetMrpGanttQuery(Guid RunId, string? From, string? To, IReadOnlyList<string> WorkCenterIds) : IQuery<MrpGanttDto>;
