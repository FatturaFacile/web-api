// <copyright file="UpdateProjectCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Changes the master data of an open project.</summary>
public sealed record UpdateProjectCommand : ProjectFields, ICommand<ProjectDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the progress.</summary>
    public Optional<decimal?> ProgressPercentage { get; init; }
}
