// <copyright file="SaveContactAddressCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Addresses;

/// <summary>
/// Creates an address of a contact ("POST /api/v1/crm/contacts/{id}/addresses") or updates the supplied fields of one
/// ("PUT /api/v1/crm/contacts/{id}/addresses/{addressId}").
/// </summary>
/// <param name="ContactId">The contact identifier.</param>
/// <param name="AddressId">The address to update, or <see langword="null"/> to create one.</param>
public sealed record SaveContactAddressCommand(Guid ContactId, Guid? AddressId = null) : ICommand<ContactAddressDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the purpose.
    /// </summary>
    public Optional<string?> Type { get; init; }

    /// <summary>
    /// Gets the label.
    /// </summary>
    public Optional<string?> Label { get; init; }

    /// <summary>
    /// Gets the recipient name.
    /// </summary>
    public Optional<string?> RecipientName { get; init; }

    /// <summary>
    /// Gets the street.
    /// </summary>
    public Optional<string?> Street { get; init; }

    /// <summary>
    /// Gets the house number.
    /// </summary>
    public Optional<string?> HouseNumber { get; init; }

    /// <summary>
    /// Gets the postal code.
    /// </summary>
    public Optional<string?> PostalCode { get; init; }

    /// <summary>
    /// Gets the city.
    /// </summary>
    public Optional<string?> City { get; init; }

    /// <summary>
    /// Gets the state or canton.
    /// </summary>
    public Optional<string?> StateCanton { get; init; }

    /// <summary>
    /// Gets the country code.
    /// </summary>
    public Optional<string?> Country { get; init; }

    /// <summary>
    /// Gets the default flag.
    /// </summary>
    public Optional<bool?> IsDefault { get; init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public Optional<string?> Notes { get; init; }
}
