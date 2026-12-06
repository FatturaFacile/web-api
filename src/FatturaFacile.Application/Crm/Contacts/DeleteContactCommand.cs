// <copyright file="DeleteContactCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Contacts;

/// <summary>
/// Deletes a contact with its addresses and persons ("DELETE /api/v1/crm/contacts/{id}"); its child contacts are
/// detached from it.
/// </summary>
/// <param name="Id">The contact identifier.</param>
public sealed record DeleteContactCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
