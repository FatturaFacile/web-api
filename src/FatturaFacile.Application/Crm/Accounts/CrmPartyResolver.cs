// <copyright file="CrmPartyResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Accounts;

/// <summary>Finds the contact of a company in the contact master, or creates it, so that sales documents and the CRM share it.</summary>
/// <param name="contacts">The contacts.</param>
public sealed class CrmPartyResolver(IRepository<Contact> contacts)
{
    /// <summary>Returns the only contact with the same VAT number, fiscal code or e-mail.</summary>
    /// <param name="vatNumber">The VAT number.</param>
    /// <param name="fiscalCode">The fiscal code.</param>
    /// <param name="email">The e-mail.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contact, or null when none or several match.</returns>
    public async Task<Contact?> FindUniqueAsync(string? vatNumber, string? fiscalCode, string? email, CancellationToken cancellationToken)
    {
        var vat = string.IsNullOrWhiteSpace(vatNumber) ? null : Contact.NormalizeIdentifier(vatNumber);
        var fiscal = string.IsNullOrWhiteSpace(fiscalCode) ? null : Contact.NormalizeIdentifier(fiscalCode);
        var mail = string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();
        if (vat is null && fiscal is null && mail is null)
        {
            return null;
        }

#pragma warning disable CA1304, CA1311, CA1862, MA0011, RCS1155 // The comparison is translated to SQL.
        var byVat = await contacts.ListAsync(c => vat != null && c.VatNumber == vat, cancellationToken).ConfigureAwait(false);
        var byFiscalCode = await contacts.ListAsync(c => fiscal != null && c.FiscalCode == fiscal, cancellationToken).ConfigureAwait(false);
        var byMail = await contacts.ListAsync(c => mail != null && c.Email != null && c.Email.ToLower() == mail, cancellationToken).ConfigureAwait(false);
#pragma warning restore CA1304, CA1311, CA1862, MA0011, RCS1155
        var matches = byVat.Concat(byFiscalCode).Concat(byMail).DistinctBy(c => c.Id).ToList();
        return matches.Count == 1 ? matches[0] : null;
    }

    /// <summary>Creates a customer contact.</summary>
    /// <param name="country">The country; "IT" when empty.</param>
    /// <param name="companyName">The company name.</param>
    /// <param name="firstName">The first name.</param>
    /// <param name="lastName">The last name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new contact, not yet saved.</returns>
    public async Task<Contact> CreateAsync(string? country, string? companyName, string? firstName, string? lastName, CancellationToken cancellationToken)
    {
        var contact = new Contact(ContactTypes.Customer, string.IsNullOrWhiteSpace(country) ? "IT" : country.ToUpperInvariant());
        contact.SetLegalProfile(contact.LegalType, companyName, firstName, lastName);
        await contacts.AddAsync(contact, cancellationToken).ConfigureAwait(false);
        return contact;
    }
}
