// <copyright file="UpdateCaseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Changes the priority, notes, collector or next action day of an open case; only the fields sent are changed.</summary>
public sealed record UpdateCaseCommand : ICommand<CollectionCaseDto>, ITransactionalRequest
{
    /// <summary>Gets the case.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the priority: low, normal or high.</summary>
    public Optional<string?> Priority { get; init; }

    /// <summary>Gets the notes; null clears them.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the collector; null clears it.</summary>
    public Optional<Guid?> CollectorId { get; init; }

    /// <summary>Gets the day of the next action; null clears it.</summary>
    public Optional<DateOnly?> NextActionOn { get; init; }
}
