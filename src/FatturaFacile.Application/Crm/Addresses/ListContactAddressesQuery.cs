// <copyright file="ListContactAddressesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Addresses;

/// <summary>
/// Lists the addresses of a contact, default first ("GET /api/v1/crm/contacts/{id}/addresses").
/// </summary>
/// <param name="ContactId">The contact identifier.</param>
/// <param name="Type">Exact address type filter, when not blank.</param>
public sealed record ListContactAddressesQuery(Guid ContactId, string? Type = null) : IQuery<IReadOnlyList<ContactAddressDto>>;
