// <copyright file="DeleteContactPersonCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Persons;

/// <summary>
/// Deletes a person of a contact ("DELETE /api/v1/crm/contacts/{id}/persons/{personId}"); when it was the primary
/// person the oldest remaining person takes over.
/// </summary>
/// <param name="ContactId">The contact identifier.</param>
/// <param name="PersonId">The person identifier.</param>
public sealed record DeleteContactPersonCommand(Guid ContactId, Guid PersonId) : ICommand<bool>, ITransactionalRequest;
