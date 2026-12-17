// <copyright file="ListMilestonesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.ProjectManagement.Projects;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Milestones;

/// <summary>Lists the milestones of a project in date order.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListMilestonesQuery(Guid ProjectId, GridRequest Grid) : IRequest<GridResult<ProjectMilestoneDto>>;
