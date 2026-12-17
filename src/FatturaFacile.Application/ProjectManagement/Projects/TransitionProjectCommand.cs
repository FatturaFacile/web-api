// <copyright file="TransitionProjectCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Starts, pauses, resumes or completes a project.</summary>
/// <param name="Id">The project.</param>
/// <param name="Transition">The step.</param>
/// <param name="Reason">The reason.</param>
public sealed record TransitionProjectCommand(Guid Id, ProjectTransition Transition, string? Reason) : ICommand<ProjectDto>, ITransactionalRequest;
