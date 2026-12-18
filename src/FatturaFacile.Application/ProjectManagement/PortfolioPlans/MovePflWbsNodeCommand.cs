// <copyright file="MovePflWbsNodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Moves a WBS node under another parent or to another position.</summary>
public sealed record MovePflWbsNodeCommand : ICommand<PflWbsNodeDto>, ITransactionalRequest
{
    /// <summary>Gets the project of the node.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the node.</summary>
    public Guid NodeId { get; init; }

    /// <summary>Gets the new parent; null or absent moves the node to the top level.</summary>
    public Optional<Guid?> ParentNodeId { get; init; }

    /// <summary>Gets the new position; absent keeps the current one.</summary>
    public Optional<int?> SortOrder { get; init; }
}
