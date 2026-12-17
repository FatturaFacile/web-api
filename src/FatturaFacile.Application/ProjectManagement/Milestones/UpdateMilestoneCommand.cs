// <copyright file="UpdateMilestoneCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Projects;

namespace FatturaFacile.Application.ProjectManagement.Milestones;

/// <summary>Changes a milestone that is not billed yet.</summary>
public sealed record UpdateMilestoneCommand : MilestoneFields, ICommand<ProjectMilestoneDto>, ITransactionalRequest
{
    /// <summary>Gets the milestone.</summary>
    public Guid Id { get; init; }
}
