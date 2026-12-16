// <copyright file="ComputeAbcCostingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>Costs batches with the activity based method.</summary>
public sealed record ComputeAbcCostingCommand : ICommand<IReadOnlyList<AbcComputedDto>>, ITransactionalRequest
{
    /// <summary>Gets the accounting standard.</summary>
    public Optional<string?> AccountingStandard { get; init; }

    /// <summary>Gets the allocation run the figures belong to.</summary>
    public Optional<Guid?> RunId { get; init; }

    /// <summary>Gets a value indicating whether the calculations are stored (default).</summary>
    public Optional<bool?> Persist { get; init; }

    /// <summary>Gets the batches.</summary>
    public IReadOnlyList<AbcItemInput> Items { get; init; } = [];
}
