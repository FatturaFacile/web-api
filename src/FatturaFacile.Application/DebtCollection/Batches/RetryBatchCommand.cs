// <copyright file="RetryBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Batches;

/// <summary>Queues the failed notices of a batch again and sends them.</summary>
public sealed record RetryBatchCommand : ICommand<BatchDto>, ITransactionalRequest
{
    /// <summary>Gets the batch.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the channel; accepted and checked, but the notices keep the channel of the batch (as in Laravel).</summary>
    public Optional<string?> Channel { get; init; }
}
