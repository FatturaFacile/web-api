// <copyright file="ContractPartyNames.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ContractRegister.Parties;

/// <summary>
/// Resolves the name of a party from the contact, supplier or user it points at (Laravel "ContractPartyController::nameOf"); an
/// external person, or a record that is gone, keeps the name stored with the link.
/// </summary>
/// <param name="contacts">The contacts.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="users">The directory of users.</param>
public sealed class ContractPartyNames(IRepository<Contact> contacts, IRepository<Supplier> suppliers, IUserDirectory users)
{
    /// <summary>Builds the view of a party with its resolved name.</summary>
    /// <param name="party">The party.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<ContractPartyDto> PresentAsync(ContractParty party, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(party);
        return PresentCoreAsync(party, cancellationToken);
    }

    private static string? ContactName(Contact contact)
    {
        if (!string.IsNullOrWhiteSpace(contact.CompanyName))
        {
            return contact.CompanyName;
        }

        var person = $"{contact.FirstName} {contact.LastName}".Trim();
        return person.Length == 0 ? null : person;
    }

    private async Task<ContractPartyDto> PresentCoreAsync(ContractParty party, CancellationToken cancellationToken)
    {
        var name = party.PartyId is { } id ? await ResolveAsync(party.PartyType, id, cancellationToken).ConfigureAwait(false) : null;
        return new ContractPartyDto(party.Id, party.PartyType, party.PartyId, name ?? party.Name, party.Role, party.Email, party.Notes);
    }

    private async Task<string?> ResolveAsync(string type, Guid id, CancellationToken cancellationToken)
    {
        switch (type)
        {
            case ContractPartyTypes.Contact:
                var contact = (await contacts.ListAsync(c => c.Id == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
                return contact is null ? null : ContactName(contact);
            case ContractPartyTypes.Supplier:
                return (await suppliers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false))?.CompanyName;
            case ContractPartyTypes.User:
                return (await users.FindAsync(id, cancellationToken).ConfigureAwait(false))?.Name;
            default:
                return null;
        }
    }

}
