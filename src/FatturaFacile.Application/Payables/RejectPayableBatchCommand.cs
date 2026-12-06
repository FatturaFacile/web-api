// <copyright file="RejectPayableBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The CFO rejects a batch: its items are free again.
/// </summary>
/// <param name="BatchId">The batch.</param>
public sealed record RejectPayableBatchCommand(Guid BatchId) : ICommand<PayableBatchDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the reason of the rejection.
    /// </summary>
    public Optional<string?> Reason { get; init; }
}
