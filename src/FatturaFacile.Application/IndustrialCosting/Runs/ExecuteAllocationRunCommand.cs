// <copyright file="ExecuteAllocationRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>Simulates the secondary allocation of a period, or closes the period.</summary>
public sealed record ExecuteAllocationRunCommand : ICommand<AllocationRunDto>, ITransactionalRequest
{
    /// <summary>Gets a value indicating whether the period is closed.</summary>
    public bool Close { get; init; }

    /// <summary>Gets the year.</summary>
    public Optional<int?> PeriodYear { get; init; }

    /// <summary>Gets the month.</summary>
    public Optional<int?> PeriodMonth { get; init; }

    /// <summary>Gets the standard.</summary>
    public Optional<string?> AccountingStandard { get; init; }

    /// <summary>Gets the algorithm.</summary>
    public Optional<string?> AllocationMethod { get; init; }

    /// <summary>Gets a value indicating whether the actual costs are read from the ledger; yes by default.</summary>
    public Optional<bool?> CollectFromErp { get; init; }

    /// <summary>Gets the hours per center.</summary>
    public IReadOnlyList<CenterHoursInput> Hours { get; init; } = [];
}
