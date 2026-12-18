// <copyright file="SetManualEtcCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Sets or clears the manual bottom-up estimate to complete of a project or of one of its WBS nodes, then recomputes the snapshot.</summary>
public sealed record SetManualEtcCommand : ICommand<FinancialSnapshotDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the task (WBS node); none for the project.</summary>
    public Optional<Guid?> WbsNodeId { get; init; }

    /// <summary>Gets the estimate to complete; null clears the manual estimate. The field must be sent.</summary>
    public Optional<decimal?> EstimateToComplete { get; init; }

    /// <summary>Gets why.</summary>
    public Optional<string?> Reason { get; init; }
}
