// <copyright file="CloseProjectCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Projects;

namespace FatturaFacile.Application.ProjectManagement.Closing;

/// <summary>Closes a project after its checks and books the final settlement.</summary>
public sealed record CloseProjectCommand : ICommand<ProjectDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
