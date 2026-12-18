// <copyright file="CreatePflDependencyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Links two WBS nodes of a project.</summary>
public sealed record CreatePflDependencyCommand : ICommand<PflDependencyDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the node that comes first.</summary>
    public Optional<Guid?> PredecessorNodeId { get; init; }

    /// <summary>Gets the node that depends on it.</summary>
    public Optional<Guid?> SuccessorNodeId { get; init; }

    /// <summary>Gets the link type (FS, SS, FF or SF).</summary>
    public Optional<string?> DependencyType { get; init; }

    /// <summary>Gets the lag in days.</summary>
    public Optional<int?> LagDays { get; init; }
}
