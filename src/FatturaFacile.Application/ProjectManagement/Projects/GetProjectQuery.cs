// <copyright file="GetProjectQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Reads a project with phases and milestones.</summary>
/// <param name="Id">The project.</param>
public sealed record GetProjectQuery(Guid Id) : IRequest<ProjectDto>;
