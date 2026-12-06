// <copyright file="GetContactQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Contacts;

/// <summary>
/// Gets a contact with its addresses and persons ("GET /api/v1/crm/contacts/{id}").
/// </summary>
/// <param name="Id">The contact identifier.</param>
public sealed record GetContactQuery(Guid Id) : IQuery<ContactDto>;
