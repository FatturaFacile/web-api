// <copyright file="ExecuteAllocationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Posts the allocation of a month.</summary>
public sealed record ExecuteAllocationCommand : ICommand<AllocationRunDto>, ITransactionalRequest
{
    /// <summary>Gets the fiscal year.</summary>
    public Optional<int?> FiscalYear { get; init; }

    /// <summary>Gets the fiscal month.</summary>
    public Optional<int?> FiscalMonth { get; init; }
}
