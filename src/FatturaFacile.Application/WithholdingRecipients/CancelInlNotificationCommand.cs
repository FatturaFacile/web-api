// <copyright file="CancelInlNotificationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Cancels an INL communication.</summary>
/// <param name="Id">The communication.</param>
public sealed record CancelInlNotificationCommand(Guid Id) : ICommand<RecipientInlNotificationDto>, ITransactionalRequest;
