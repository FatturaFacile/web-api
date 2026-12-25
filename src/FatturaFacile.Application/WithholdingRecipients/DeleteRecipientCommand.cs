// <copyright file="DeleteRecipientCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Deletes a recipient without posted compensations.</summary>
/// <param name="Id">The recipient.</param>
public sealed record DeleteRecipientCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
