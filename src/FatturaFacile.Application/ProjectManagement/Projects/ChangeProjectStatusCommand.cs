// <copyright file="ChangeProjectStatusCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Moves a project to a target status.</summary>
/// <param name="Id">The project.</param>
/// <param name="Status">The target status, normalised.</param>
/// <param name="Reason">The reason.</param>
public sealed record ChangeProjectStatusCommand(Guid Id, string? Status, string? Reason) : ICommand<ProjectDto>, ITransactionalRequest;
