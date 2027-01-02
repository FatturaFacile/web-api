// <copyright file="RegistryDuplicateDetector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Associations.RegistryImports;

/// <summary>
/// Finds the person a set of data may already belong to. The tax code is decisive; the email and the name with the date
/// of birth only point at a possible duplicate, for instance because a family shares an address.
/// </summary>
/// <param name="members">The registry.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="tenants">The current company.</param>
/// <param name="options">The options of the module.</param>
/// <param name="protector">The protector of personal data.</param>
public sealed class RegistryDuplicateDetector(
    IRepository<AssociationMember> members,
    IRepository<Contact> contacts,
    ITenantProvider tenants,
    IOptions<AssociationOptions> options,
    ISecretProtector protector)
{
    /// <summary>Looks for the person.</summary>
    /// <param name="person">The data, by column.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The possible duplicate, or <see langword="null"/>.</returns>
    public Task<RegistryImportDuplicateDto?> FindAsync(IReadOnlyDictionary<string, string> person, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(person);
        return FindCoreAsync(person, cancellationToken);
    }

    private static string Value(IReadOnlyDictionary<string, string> person, string key) =>
        person.TryGetValue(key, out var value) ? value.Trim() : string.Empty;

    private async Task<RegistryImportDuplicateDto?> FindCoreAsync(IReadOnlyDictionary<string, string> person, CancellationToken cancellationToken)
    {
        var taxCode = Value(person, "tax_code");
        if (taxCode.Length > 0 && tenants.TenantId is { } tenantId)
        {
            var hash = AssociationBlindIndex.TaxCode(taxCode, tenantId, options.Value.CredentialSecret);
            var holders = await members.ListAsync(m => m.TaxCodeHash == hash, cancellationToken).ConfigureAwait(false);
            if (holders.Count > 0)
            {
                return new RegistryImportDuplicateDto(holders[0].Id, "tax_code");
            }
        }

#pragma warning disable CA1304, CA1311, CA1862, MA0011 // Translated to SQL LOWER by the provider.
        var email = Value(person, "email").ToLowerInvariant();
        if (email.Length > 0)
        {
            var cards = await contacts.ListAsync(c => c.Email != null && c.Email.ToLower() == email, cancellationToken).ConfigureAwait(false);
            if (await MemberOfAsync(cards, cancellationToken).ConfigureAwait(false) is { Count: > 0 } sharing)
            {
                return new RegistryImportDuplicateDto(sharing[0].Id, "email");
            }
        }

        var firstName = Value(person, "first_name").ToLowerInvariant();
        var lastName = Value(person, "last_name").ToLowerInvariant();
        var birthDate = Value(person, "birth_date");
        if (firstName.Length == 0 || lastName.Length == 0 || birthDate.Length == 0)
        {
            return null;
        }

        var namesakes = await contacts
            .ListAsync(c => c.FirstName != null && c.LastName != null && c.FirstName.ToLower() == firstName && c.LastName.ToLower() == lastName, cancellationToken)
            .ConfigureAwait(false);
#pragma warning restore CA1304, CA1311, CA1862, MA0011
        var same = (await MemberOfAsync(namesakes, cancellationToken).ConfigureAwait(false))
            .FirstOrDefault(m => string.Equals(protector.Reveal(m.BirthDateProtected), birthDate, StringComparison.Ordinal));
        return same is null ? null : new RegistryImportDuplicateDto(same.Id, "name_birth_date");
    }

    private async Task<IReadOnlyList<AssociationMember>> MemberOfAsync(IReadOnlyList<Contact> cards, CancellationToken cancellationToken)
    {
        if (cards.Count == 0)
        {
            return [];
        }

        var ids = cards.Select(c => c.Id).ToList();
        return await members.ListAsync(m => ids.Contains(m.ContactId), cancellationToken).ConfigureAwait(false);
    }
}
