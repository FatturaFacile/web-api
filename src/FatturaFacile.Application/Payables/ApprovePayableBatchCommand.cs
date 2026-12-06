// <copyright file="ApprovePayableBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The CFO approves a batch. The approver must be neither the author nor the submitter.
/// </summary>
/// <param name="BatchId">The batch.</param>
public sealed record ApprovePayableBatchCommand(Guid BatchId) : ICommand<PayableBatchDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the optional note of the decision.
    /// </summary>
    public Optional<string?> Reason { get; init; }
}
