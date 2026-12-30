// <copyright file="ManualSdsSendCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Sends a safety data sheet to a customer by hand.</summary>
public sealed record ManualSdsSendCommand : ICommand<SdsDeliveryDto>, ITransactionalRequest, IIdempotentRequest
{
    /// <inheritdoc/>
    public string? IdempotencyKey { get; init; }

    /// <summary>Gets the CustomerId value.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the ProductId value.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the RevisionId value.</summary>
    public Guid? RevisionId { get; init; }

    /// <summary>Gets the Language value.</summary>
    public string? Language { get; init; }
}
