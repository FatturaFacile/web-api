// <copyright file="DisputeReceivableItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Opens or closes the dispute of a receivable item.
/// </summary>
/// <param name="ItemId">The item.</param>
public sealed record DisputeReceivableItemCommand(Guid ItemId) : ICommand<ReceivableItemDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets a value indicating whether the item is disputed.
    /// </summary>
    public Optional<bool?> Disputed { get; init; }

    /// <summary>
    /// Gets the reason of the dispute.
    /// </summary>
    public Optional<string?> Reason { get; init; }
}
