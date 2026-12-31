// <copyright file="MarkInlNotificationSentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Records that an INL communication was sent.</summary>
/// <param name="Id">The communication.</param>
/// <param name="ProtocolReference">The protocol number.</param>
/// <param name="SentAt">When it was sent; now when not set.</param>
public sealed record MarkInlNotificationSentCommand(Guid Id, string? ProtocolReference, DateTime? SentAt) : ICommand<RecipientInlNotificationDto>, ITransactionalRequest;
