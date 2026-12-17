// <copyright file="ListProjectsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Lists the projects, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status.</param>
/// <param name="ProjectType">The project type.</param>
/// <param name="ContactId">The customer.</param>
/// <param name="ProjectManagerUserId">The project manager.</param>
/// <param name="Search">The text of the number or name.</param>
public sealed record ListProjectsQuery(GridRequest Grid, string? Status, string? ProjectType, Guid? ContactId, Guid? ProjectManagerUserId, string? Search)
    : IRequest<GridResult<ProjectDto>>;
