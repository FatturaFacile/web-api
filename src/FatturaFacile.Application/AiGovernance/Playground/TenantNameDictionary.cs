// <copyright file="TenantNameDictionary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiGovernance.Common;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiGovernance.Playground;

/// <summary>
/// The names a company knows (customers, suppliers, contact persons and users) for the named entity recognition of the redactor
/// (Laravel "TenantNameDictionary"). The list is read from the data of the current company only and is never mixed with another one.
/// </summary>
/// <param name="contacts">The contacts.</param>
/// <param name="contactPersons">The contact persons.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="memberships">The members of the companies.</param>
/// <param name="users">The user directory.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenant">The current company.</param>
public sealed class TenantNameDictionary(
    IRepository<Contact> contacts,
    IRepository<ContactPerson> contactPersons,
    IRepository<Supplier> suppliers,
    IRepository<TenantMembership> memberships,
    IUserDirectory users,
    IQueryExecutor executor,
    ITenantProvider tenant)
{
    /// <summary>Reads the names of the current company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The person names and the company names, without duplicates.</returns>
    public async Task<TenantNames> ForTenantAsync(CancellationToken cancellationToken)
    {
        const int limit = AiGovernanceDefaults.NameDictionaryMaxRows;
        var persons = new List<string>();
        var organizations = new List<string>();
        var rows = await executor.ToListAsync(contacts.Query().Take(limit).Select(c => new { c.CompanyName, c.FirstName, c.LastName }), cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            AddPerson(persons, row.FirstName, row.LastName);
            AddName(organizations, row.CompanyName);
        }

        var contactNames = await executor.ToListAsync(contactPersons.Query().Take(limit).Select(p => new { p.FirstName, p.LastName }), cancellationToken).ConfigureAwait(false);
        foreach (var row in contactNames)
        {
            AddPerson(persons, row.FirstName, row.LastName);
        }

        foreach (var name in await executor.ToListAsync(suppliers.Query().Take(limit).Select(s => s.CompanyName), cancellationToken).ConfigureAwait(false))
        {
            AddName(organizations, name);
        }

        await AddUsersAsync(persons, limit, cancellationToken).ConfigureAwait(false);
        return new TenantNames([.. persons.Distinct(StringComparer.Ordinal)], [.. organizations.Distinct(StringComparer.Ordinal)]);
    }

    private static void AddPerson(List<string> persons, string? first, string? last)
    {
        var given = first?.Trim() ?? string.Empty;
        var family = last?.Trim() ?? string.Empty;
        if (given.Length > 0 && family.Length > 0)
        {
            persons.Add(given + " " + family);
            persons.Add(family + " " + given);
        }
    }

    private static void AddName(List<string> names, string? name)
    {
        var trimmed = name?.Trim() ?? string.Empty;
        if (trimmed.Length >= AiGovernanceDefaults.NameMinLength)
        {
            names.Add(trimmed);
        }
    }

    private async Task AddUsersAsync(List<string> persons, int limit, CancellationToken cancellationToken)
    {
        var companyId = tenant.TenantId;
        var members = await executor.ToListAsync(memberships.Query().Where(m => m.TenantId == companyId).Select(m => m.UserId).Take(limit), cancellationToken).ConfigureAwait(false);
        foreach (var member in members)
        {
            AddName(persons, (await users.FindAsync(member, cancellationToken).ConfigureAwait(false))?.Name);
        }
    }
}
