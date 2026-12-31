// <copyright file="CustomsPartyReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Customs;

/// <summary>Reads the parties of a declaration from the contacts.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="addresses">The addresses.</param>
public sealed class CustomsPartyReader(IRepository<Contact> contacts, IRepository<ContactAddress> addresses)
{
    /// <summary>Reads a party, with the default address of the contact.</summary>
    /// <param name="contactId">The contact, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The party, or <see langword="null"/>.</returns>
    public Task<CustomsParty?> ReadAsync(Guid? contactId, CancellationToken cancellationToken) => ReadCoreAsync(contactId, cancellationToken);

    private async Task<CustomsParty?> ReadCoreAsync(Guid? contactId, CancellationToken cancellationToken)
    {
        if (contactId is not { } id || await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is not { } contact)
        {
            return null;
        }

        var address = (await addresses.ListAsync(a => a.ContactId == id, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(a => a.IsDefault)
            .ThenBy(a => a.Id)
            .FirstOrDefault();
        return new CustomsParty(
            contact.CompanyName ?? $"{contact.FirstName} {contact.LastName}".Trim(),
            address is null ? null : $"{address.Street} {address.HouseNumber}".Trim(),
            address?.PostalCode,
            address?.City,
            address?.Country ?? contact.Country,
            contact.VatNumber);
    }
}
