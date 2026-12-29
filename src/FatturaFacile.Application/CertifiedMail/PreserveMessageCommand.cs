// <copyright file="PreserveMessageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Hands the cryptographic bundle of a message over to the digital preservation.</summary>
/// <param name="Id">The message.</param>
public sealed record PreserveMessageCommand(Guid Id) : ICommand<MessageDetailDto>, ITransactionalRequest;
