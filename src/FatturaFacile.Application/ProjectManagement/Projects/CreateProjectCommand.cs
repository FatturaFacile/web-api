// <copyright file="CreateProjectCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Opens a project in draft.</summary>
public sealed record CreateProjectCommand : ProjectFields, ICommand<ProjectDto>, ITransactionalRequest
{
    /// <summary>Gets the customer.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the portfolio; not supported yet.</summary>
    public Guid? PortfolioId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the parent project.</summary>
    public Guid? ParentProjectId { get; init; }

    /// <summary>Gets the number.</summary>
    public string? ProjectNumber { get; init; }

    /// <summary>Gets the project type.</summary>
    public string? ProjectType { get; init; }

    /// <summary>Gets the currency.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the initial phases.</summary>
    public IReadOnlyList<PhaseInput> Phases { get; init; } = [];

    /// <summary>Gets the initial milestones.</summary>
    public IReadOnlyList<MilestoneInput> Milestones { get; init; } = [];
}
