// <copyright file="SetDefaultContactAddressCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Addresses;

/// <summary>
/// Makes an address the default one of its type ("POST /api/v1/crm/contacts/{id}/addresses/{addressId}/default").
/// </summary>
/// <param name="ContactId">The contact identifier.</param>
/// <param name="AddressId">The address identifier.</param>
public sealed record SetDefaultContactAddressCommand(Guid ContactId, Guid AddressId) : ICommand<ContactAddressDto>, ITransactionalRequest;
