// <copyright file="CompleteMilestoneCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Projects;

namespace FatturaFacile.Application.ProjectManagement.Milestones;

/// <summary>Marks a milestone as reached.</summary>
/// <param name="Id">The milestone.</param>
public sealed record CompleteMilestoneCommand(Guid Id) : ICommand<ProjectMilestoneDto>, ITransactionalRequest;
