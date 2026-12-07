// <copyright file="DeleteUs1099RecipientCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Deletes a 1099 recipient with its payments (Laravel "Us1099Controller@destroyRecipient").
/// </summary>
/// <param name="Id">The recipient identifier.</param>
public sealed record DeleteUs1099RecipientCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
