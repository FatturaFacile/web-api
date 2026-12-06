// <copyright file="ListContactPersonsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Persons;

/// <summary>
/// Lists the persons of a contact, primary first ("GET /api/v1/crm/contacts/{id}/persons").
/// </summary>
/// <param name="ContactId">The contact identifier.</param>
/// <param name="Role">Exact role filter, when not blank.</param>
public sealed record ListContactPersonsQuery(Guid ContactId, string? Role = null) : IQuery<IReadOnlyList<ContactPersonDto>>;
