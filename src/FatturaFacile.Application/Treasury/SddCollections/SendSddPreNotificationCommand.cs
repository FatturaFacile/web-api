// <copyright file="SendSddPreNotificationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Gives the advance notice of one direct debit.</summary>
public sealed record SendSddPreNotificationCommand : ICommand<SddPreNotificationDto>, ITransactionalRequest
{
    /// <summary>Gets the receivable.</summary>
    public Optional<Guid?> ReceivableItemId { get; init; }

    /// <summary>Gets the collection date.</summary>
    public Optional<DateOnly?> CollectionDate { get; init; }

    /// <summary>Gets the channel (email by default).</summary>
    public Optional<string?> Channel { get; init; }
}
