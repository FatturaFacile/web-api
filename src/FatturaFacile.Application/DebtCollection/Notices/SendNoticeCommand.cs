// <copyright file="SendNoticeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>Sends a notice on its channel, or on another one.</summary>
public sealed record SendNoticeCommand : ICommand<NoticeDto>, ITransactionalRequest
{
    /// <summary>Gets the notice.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the channel; the channel of the notice by default.</summary>
    public Optional<string?> Channel { get; init; }
}
