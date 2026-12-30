// <copyright file="EnrolmentCandidateRegistrar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Enrolment;

/// <summary>Creates a candidate from a public application: contact, member, registry type and, for a minor, guardian.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="members">The members.</param>
/// <param name="registryTypes">The registry types.</param>
/// <param name="registryAssignments">The registry assignments.</param>
/// <param name="guardianships">The guardianships.</param>
/// <param name="protector">The field protection.</param>
/// <param name="timeProvider">The time provider.</param>
public sealed class EnrolmentCandidateRegistrar(
    IRepository<Contact> contacts,
    IRepository<AssociationMember> members,
    IRepository<AssociationRegistryType> registryTypes,
    IRepository<AssociationRegistryAssignment> registryAssignments,
    IRepository<AssociationGuardianship> guardianships,
    ISecretProtector protector,
    TimeProvider timeProvider)
{
    /// <summary>Registers a validated candidate. The caller saves the changes.</summary>
    /// <param name="person">The data.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="taxCodeHash">The blind index of the tax code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The member.</returns>
    public Task<AssociationMember> RegisterAsync(EnrolmentPerson person, Tenant tenant, string taxCodeHash, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(person);
        ArgumentNullException.ThrowIfNull(tenant);
        return RegisterCoreAsync(person, tenant, taxCodeHash, cancellationToken);
    }

    private async Task<AssociationMember> RegisterCoreAsync(EnrolmentPerson person, Tenant tenant, string taxCodeHash, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var contact = await AddContactAsync(tenant, person.FirstName, person.LastName, person.Email, person.Phone, cancellationToken).ConfigureAwait(false);
        var member = new AssociationMember
        {
            ContactId = contact.Id,
            Status = "candidate",
            BirthDateProtected = protector.Seal(person.BirthDate),
            BirthPlaceProtected = protector.Seal(person.BirthPlace),
            GenderProtected = protector.Seal(person.Gender),
            TaxCodeProtected = protector.Protect(person.TaxCode!.Trim().ToUpperInvariant()),
            TaxCodeHash = taxCodeHash,
        };
        await members.AddAsync(member, cancellationToken).ConfigureAwait(false);

        var types = await registryTypes.ListAsync(t => t.Kind == AssociationRegistryType.CandidateKind && t.IsActive, cancellationToken).ConfigureAwait(false);
        if (types.Count > 0)
        {
            await registryAssignments.AddAsync(
                new AssociationRegistryAssignment { MemberId = member.Id, RegistryTypeId = types[0].Id, ValidFrom = today },
                cancellationToken).ConfigureAwait(false);
        }

        if (member.IsMinor(protector, today))
        {
            await LinkGuardianAsync(member, person, tenant, cancellationToken).ConfigureAwait(false);
        }

        return member;
    }

    private async Task<Contact> AddContactAsync(Tenant tenant, string? firstName, string? lastName, string? email, string? phone, CancellationToken cancellationToken)
    {
        var contact = new Contact(ContactTypes.Customer, tenant.Country);
        contact.AssignTenant(tenant.Id);
        contact.SetLegalProfile(legalType: null, companyName: null, firstName, lastName);
        contact.SetChannels(email, phone);
        await contacts.AddAsync(contact, cancellationToken).ConfigureAwait(false);
        return contact;
    }

    private async Task LinkGuardianAsync(AssociationMember minor, EnrolmentPerson person, Tenant tenant, CancellationToken cancellationToken)
    {
        var email = person.GuardianEmail!.Trim().ToLowerInvariant();
#pragma warning disable CA1304, CA1311, CA1862, MA0011 // Translated to SQL LOWER by the provider.
        var known = await contacts.ListAsync(c => c.Email != null && c.Email.ToLower() == email, cancellationToken).ConfigureAwait(false);
#pragma warning restore CA1304, CA1311, CA1862, MA0011
        var knownIds = known.Select(c => c.Id).ToHashSet();
        var links = knownIds.Count == 0
            ? []
            : await guardianships.ListAsync(g => knownIds.Contains(g.GuardianContactId), cancellationToken).ConfigureAwait(false);
        var guardianId = links.Count > 0
            ? links[0].GuardianContactId
            : (await AddContactAsync(tenant, person.GuardianFirstName, person.GuardianLastName, person.GuardianEmail.Trim(), person.GuardianPhone, cancellationToken).ConfigureAwait(false)).Id;

        await guardianships.AddAsync(
            new AssociationGuardianship
            {
                MinorMemberId = minor.Id,
                GuardianContactId = guardianId,
                Relationship = person.GuardianRelationship ?? "parent",
                IsPrimary = true,
            },
            cancellationToken).ConfigureAwait(false);
    }
}
