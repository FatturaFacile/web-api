// <copyright file="DeleteContactAddressCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Addresses;

/// <summary>
/// Deletes an address of a contact ("DELETE /api/v1/crm/contacts/{id}/addresses/{addressId}"); when it was the default
/// address of its type the oldest remaining address of that type takes over.
/// </summary>
/// <param name="ContactId">The contact identifier.</param>
/// <param name="AddressId">The address identifier.</param>
public sealed record DeleteContactAddressCommand(Guid ContactId, Guid AddressId) : ICommand<bool>, ITransactionalRequest;
