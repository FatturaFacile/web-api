// <copyright file="RecordCollectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Collections;

/// <summary>Records an amount received against a collection; with an invoice it becomes a payment of the invoice.</summary>
/// <param name="CollectionId">The collection.</param>
public sealed record RecordCollectionCommand(Guid CollectionId) : ICommand<ReceivableCollectionDto>, ITransactionalRequest
{
    /// <summary>Gets the amount.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Gets the day, today when omitted.</summary>
    public DateOnly? CollectionDate { get; init; }
}
