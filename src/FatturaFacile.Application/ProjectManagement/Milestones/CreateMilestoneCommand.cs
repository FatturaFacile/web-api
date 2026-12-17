// <copyright file="CreateMilestoneCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Projects;

namespace FatturaFacile.Application.ProjectManagement.Milestones;

/// <summary>Adds a milestone to a project.</summary>
public sealed record CreateMilestoneCommand : MilestoneFields, ICommand<ProjectMilestoneDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }
}
