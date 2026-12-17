// <copyright file="ListTasksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Lists the tasks of a project in WBS order.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status.</param>
public sealed record ListTasksQuery(Guid ProjectId, GridRequest Grid, string? Status) : IRequest<GridResult<TaskDto>>;
