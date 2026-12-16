// <copyright file="GenerateWipValuationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Wip;

/// <summary>Values the work in process and finished goods of a period, replacing the previous valuation of the same standard.</summary>
public sealed record GenerateWipValuationCommand : ICommand<WipGenerationDto>, ITransactionalRequest
{
    /// <summary>Gets the year.</summary>
    public Optional<int?> PeriodYear { get; init; }

    /// <summary>Gets the month.</summary>
    public Optional<int?> PeriodMonth { get; init; }

    /// <summary>Gets the accounting standard.</summary>
    public Optional<string?> AccountingStandard { get; init; }

    /// <summary>Gets the items.</summary>
    public IReadOnlyList<WipLineInput> Lines { get; init; } = [];
}
