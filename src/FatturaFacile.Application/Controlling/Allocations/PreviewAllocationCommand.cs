// <copyright file="PreviewAllocationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Computes what a run of a month would post, without writing anything.</summary>
public sealed record PreviewAllocationCommand : ICommand<AllocationPreviewDto>
{
    /// <summary>Gets the fiscal year.</summary>
    public Optional<int?> FiscalYear { get; init; }

    /// <summary>Gets the fiscal month.</summary>
    public Optional<int?> FiscalMonth { get; init; }
}
