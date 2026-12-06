// <copyright file="ReleasePayableItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Lifts the dispute or the block of an item with an audited reason.
/// </summary>
/// <param name="ItemId">The item.</param>
public sealed record ReleasePayableItemCommand(Guid ItemId) : ICommand<PayableItemDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the audited reason.
    /// </summary>
    public Optional<string?> Reason { get; init; }
}
