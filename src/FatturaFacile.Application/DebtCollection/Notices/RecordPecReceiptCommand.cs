// <copyright file="RecordPecReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>
/// Records the acceptance or delivery receipt of a certified e-mail notice. A delivery receipt marks the notice delivered; a failed
/// delivery or a refused acceptance marks it failed. Recording a kind twice changes nothing.
/// </summary>
public sealed record RecordPecReceiptCommand : ICommand<NoticeDto>, ITransactionalRequest
{
    /// <summary>Gets the notice.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind of receipt.</summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>Gets the Message-ID of the receipt.</summary>
    public Optional<string?> MessageId { get; init; }

    /// <summary>Gets when the receipt arrived; now by default.</summary>
    public Optional<DateTime?> ReceivedAt { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
