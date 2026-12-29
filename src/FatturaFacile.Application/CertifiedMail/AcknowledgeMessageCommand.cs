// <copyright file="AcknowledgeMessageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Takes charge of a message, which stops the escalation.
/// </summary>
/// <param name="Id">The message.</param>
public sealed record AcknowledgeMessageCommand(
    Guid Id) : ICommand<MessageDetailDto>;
