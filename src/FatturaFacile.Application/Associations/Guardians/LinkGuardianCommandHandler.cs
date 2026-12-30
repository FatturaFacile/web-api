// <copyright file="LinkGuardianCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Associations.Guardians;

/// <summary>Handles <see cref="LinkGuardianCommand"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="members">The people.</param>
/// <param name="guardianships">The guardianships.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="tenants">The companies.</param>
/// <param name="protector">The field protection.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class LinkGuardianCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<AssociationGuardianship> guardianships,
    IRepository<Contact> contacts,
    IRepository<Tenant> tenants,
    ISecretProtector protector,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<LinkGuardianCommand, GuardianshipDto>
{
    /// <inheritdoc/>
    public Task<GuardianshipDto> Handle(LinkGuardianCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GuardianshipDto> HandleCoreAsync(LinkGuardianCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var member = await members.GetByIdAsync(request.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        if (!member.IsMinor(protector, DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime)))
        {
            throw AssociationErrors.RuleViolation("associations.guardian_needs_minor", "Only a minor has guardians.");
        }

        var values = request.Fields;
        var contact = await ContactAsync(member, values, cancellationToken).ConfigureAwait(false);
        if (contact.Id == member.ContactId)
        {
            throw AssociationErrors.RuleViolation("associations.guardian_is_minor", "A minor cannot be the own guardian.");
        }

        if (await guardianships.AnyAsync(g => g.MinorMemberId == member.Id && g.GuardianContactId == contact.Id, cancellationToken).ConfigureAwait(false))
        {
            throw AssociationErrors.Conflict("associations.guardian_already_linked", "This guardian is already linked.");
        }

        var link = new AssociationGuardianship
        {
            MinorMemberId = member.Id,
            GuardianContactId = contact.Id,
            Relationship = string.IsNullOrWhiteSpace(values.Relationship) ? "parent" : values.Relationship,
            IsPrimary = values.IsPrimary ?? !await guardianships.AnyAsync(g => g.MinorMemberId == member.Id, cancellationToken).ConfigureAwait(false),
            ValidFrom = AssociationInput.Day(values.ValidFrom),
            ValidTo = AssociationInput.Day(values.ValidTo),
        };
        await guardianships.AddAsync(link, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return GuardianshipMapping.ToDto(link, contact);
    }

    private async Task<Contact> ContactAsync(AssociationMember member, GuardianFields values, CancellationToken cancellationToken)
    {
        if (AssociationInput.Id(values.ContactId) is { } existing)
        {
            return await contacts.GetByIdAsync(existing, cancellationToken).ConfigureAwait(false)
                ?? throw new ValidationException([new ValidationFailure("contact_id", "The selected value does not exist.")]);
        }

        var tenant = await tenants.GetByIdAsync(member.TenantId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Company not found.");
        var contact = new Contact(ContactTypes.Customer, tenant.Country);
        contact.AssignTenant(tenant.Id);
        contact.SetLegalProfile(legalType: null, companyName: null, values.FirstName, values.LastName);
        contact.SetChannels(values.Email, values.Phone);
        await contacts.AddAsync(contact, cancellationToken).ConfigureAwait(false);
        return contact;
    }
}
