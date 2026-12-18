// <copyright file="ComputeFinancialSnapshotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Computes the financial snapshot of a project and of its WBS nodes.</summary>
public sealed record ComputeFinancialSnapshotCommand : ICommand<FinancialSnapshotDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the day to compute for; today when none.</summary>
    public Optional<DateOnly?> AsOf { get; init; }
}
