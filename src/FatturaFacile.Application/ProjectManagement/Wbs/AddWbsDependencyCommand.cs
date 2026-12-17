// <copyright file="AddWbsDependencyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Links two leaf nodes of the WBS.</summary>
public sealed record AddWbsDependencyCommand : ICommand<WbsDependencyDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the predecessor.</summary>
    public Optional<Guid?> PredecessorNodeId { get; init; }

    /// <summary>Gets the successor.</summary>
    public Optional<Guid?> SuccessorNodeId { get; init; }

    /// <summary>Gets the type.</summary>
    public Optional<string?> DependencyType { get; init; }

    /// <summary>Gets the lag.</summary>
    public Optional<int?> LagDays { get; init; }
}
