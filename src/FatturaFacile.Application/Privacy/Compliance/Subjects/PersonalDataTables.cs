// <copyright file="PersonalDataTables.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Privacy.Compliance.Subjects;

/// <summary>
/// Reads the registered personal data tables of the tenant: the row counts of the data map and the rows a retention policy
/// has to anonymise.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="addresses">The address repository.</param>
/// <param name="persons">The contact person repository.</param>
public sealed class PersonalDataTables(IRepository<Contact> contacts, IRepository<ContactAddress> addresses, IRepository<ContactPerson> persons)
{
    /// <summary>
    /// Counts the rows of a registered table.
    /// </summary>
    /// <param name="table">The table name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of rows of the tenant.</returns>
    public Task<int> CountRowsAsync(string table, CancellationToken cancellationToken) => table switch
    {
        PersonalDataRegistry.Contacts => contacts.CountAsync(predicate: null, cancellationToken),
        PersonalDataRegistry.ContactAddresses => addresses.CountAsync(predicate: null, cancellationToken),
        PersonalDataRegistry.ContactPersons => persons.CountAsync(predicate: null, cancellationToken),
        _ => Task.FromResult(0),
    };

    /// <summary>
    /// Gets the contact persons last updated before the cutoff that still hold personal data.
    /// </summary>
    /// <param name="cutoff">The cutoff (UTC).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The persons to anonymise.</returns>
    public async Task<IReadOnlyList<ContactPerson>> PendingContactPersonsAsync(DateTime cutoff, CancellationToken cancellationToken)
    {
        var rows = await persons.ListAsync(p => p.UpdatedAt < cutoff, cancellationToken).ConfigureAwait(false);
        return [.. rows.Where(p => !PersonalDataAnonymizer.IsAnonymised(p)).OrderBy(p => p.Id)];
    }

    /// <summary>
    /// Anonymises a contact person and marks it as changed.
    /// </summary>
    /// <param name="person">The person.</param>
    public void Anonymise(ContactPerson person)
    {
        PersonalDataAnonymizer.Anonymise(person);
        persons.Update(person);
    }
}
