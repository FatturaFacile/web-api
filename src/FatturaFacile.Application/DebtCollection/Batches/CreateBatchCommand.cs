// <copyright file="CreateBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Batches;

/// <summary>Dispatches notices in bulk.</summary>
public sealed record CreateBatchCommand : ICommand<BatchDto>, ITransactionalRequest
{
    /// <summary>Gets the notices, as identifiers; at least one and at most 1000.</summary>
    public Optional<IReadOnlyList<string>?> NoticeIds { get; init; }

    /// <summary>Gets the channel.</summary>
    public Optional<string?> Channel { get; init; }
}
