// <copyright file="AllocateOverheadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Allocates the overhead pool of a cost centre to projects by a driver, then recomputes their snapshots.</summary>
public sealed record AllocateOverheadCommand : ICommand<OverheadAllocationDto>, ITransactionalRequest
{
    /// <summary>Gets the key of the run: running it again replaces its lines.</summary>
    public Optional<string?> RunKey { get; init; }

    /// <summary>Gets the cost centre of the pool.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the pool in the company currency.</summary>
    public Optional<decimal?> PoolAmount { get; init; }

    /// <summary>Gets the first day of the period.</summary>
    public Optional<DateOnly?> PeriodStart { get; init; }

    /// <summary>Gets the last day of the period.</summary>
    public Optional<DateOnly?> PeriodEnd { get; init; }

    /// <summary>Gets the driver: labor_hours, direct_cost or custom_weights.</summary>
    public Optional<string?> Driver { get; init; }

    /// <summary>Gets the weights by project, for the custom weights driver.</summary>
    public Optional<IReadOnlyDictionary<string, decimal>?> Weights { get; init; }

    /// <summary>Gets the projects of the run; every open project when none.</summary>
    public Optional<IReadOnlyList<string>?> ProjectIds { get; init; }
}
