// <copyright file="ContactProjection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Contacts;

/// <summary>
/// Assembles the API representation of a contact with its addresses and persons.
/// </summary>
public static class ContactProjection
{
    /// <summary>
    /// Maps a contact and attaches its children: default addresses first, then the primary person first.
    /// </summary>
    /// <param name="mapper">The mapper.</param>
    /// <param name="contact">The contact.</param>
    /// <param name="addresses">The addresses of the contact.</param>
    /// <param name="persons">The persons of the contact.</param>
    /// <returns>The contact with its children.</returns>
    public static ContactDto Assemble(IMapper mapper, Contact contact, IEnumerable<ContactAddress> addresses, IEnumerable<ContactPerson> persons)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        ArgumentNullException.ThrowIfNull(contact);
        ArgumentNullException.ThrowIfNull(addresses);
        ArgumentNullException.ThrowIfNull(persons);
        var addressRows = addresses
            .OrderByDescending(a => a.IsDefault)
            .ThenBy(a => a.CreatedAt)
            .ThenBy(a => a.Id)
            .Select(mapper.Map<ContactAddressDto>)
            .ToList();
        var personRows = persons
            .OrderByDescending(p => p.IsPrimary)
            .ThenBy(p => p.LastName, StringComparer.Ordinal)
            .ThenBy(p => p.Id)
            .Select(mapper.Map<ContactPersonDto>)
            .ToList();
        return mapper.Map<ContactDto>(contact) with { Addresses = addressRows, Persons = personRows };
    }
}
