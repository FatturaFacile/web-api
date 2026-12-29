// <copyright file="SaveMemberCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Common.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Handles <see cref="SaveMemberCommand"/>.</summary>
/// <remarks>The contact stays the single source of name, email and phone. Health data needs its capability and is otherwise ignored.</remarks>
/// <param name="gate">The capabilities.</param>
/// <param name="members">The people.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="families">The families.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenantProvider">The current company.</param>
/// <param name="customFields">The custom field rules.</param>
/// <param name="presenter">The record presenter.</param>
/// <param name="options">The module options.</param>
/// <param name="protector">The field protection.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class SaveMemberCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<Contact> contacts,
    IRepository<AssociationFamily> families,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    MemberCustomFieldRules customFields,
    MemberPresenter presenter,
    IOptions<AssociationOptions> options,
    ISecretProtector protector,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveMemberCommand, MemberDto>
{
    /// <inheritdoc/>
    public Task<MemberDto> Handle(SaveMemberCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Pick(string? value, string? current) => value is null ? current : Blank(value);

    private static string? Blank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;

    private static DateOnly? Date(string? value, DateOnly? current) => value is null ? current : Parse(value);

    private static DateOnly? Parse(string value) => value.Length == 0 ? null : DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private string? Seal(string? value, string? current) => value is null ? current : protector.Seal(value);

    private async Task<MemberDto> HandleCoreAsync(SaveMemberCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var tenantId = tenantProvider.TenantId ?? throw AssociationErrors.CapabilityForbidden();
        var values = request.Fields;
        AssociationMember member;
        if (request.Id is { } id)
        {
            member = await members.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw AssociationErrors.NotFound("Member not found.");
        }
        else
        {
            var contact = await ContactForAsync(values, tenantId, cancellationToken).ConfigureAwait(false);
            member = new AssociationMember
            {
                ContactId = contact,
                JoinedOn = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime),
            };
            await members.AddAsync(member, cancellationToken).ConfigureAwait(false);
        }

        if (!string.IsNullOrWhiteSpace(values.TaxCode))
        {
            var hash = AssociationBlindIndex.TaxCode(values.TaxCode, tenantId, options.Value.CredentialSecret);
            var own = member.Id;
            if (await members.AnyAsync(m => m.TaxCodeHash == hash && m.Id != own, cancellationToken).ConfigureAwait(false))
            {
                throw AssociationErrors.Conflict("associations.tax_code_already_registered", "Another person has this tax code.");
            }

            member.TaxCodeProtected = protector.Protect(values.TaxCode.Trim().ToUpperInvariant());
            member.TaxCodeHash = hash;
        }
        else if (values.TaxCode is not null)
        {
            member.TaxCodeProtected = null;
            member.TaxCodeHash = null;
        }

        await ApplyAsync(member, values, cancellationToken).ConfigureAwait(false);
        if (request.Id is not null)
        {
            await UpdateContactAsync(member.ContactId, values, cancellationToken).ConfigureAwait(false);
            members.Update(member);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await presenter.PresentAsync([member], cancellationToken).ConfigureAwait(false))[0];
    }

    private async Task<Guid> ContactForAsync(MemberFields values, Guid tenantId, CancellationToken cancellationToken)
    {
        if (values.ContactId is { } existing)
        {
            return await ExistingContactAsync(existing, cancellationToken).ConfigureAwait(false);
        }

        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Company not found.");
        var contact = new Contact(ContactTypes.Customer, tenant.Country);
        contact.AssignTenant(tenant.Id);
        contact.SetLegalProfile(legalType: null, Blank(values.CompanyName), Blank(values.FirstName), Blank(values.LastName));
        contact.SetChannels(Blank(values.Email), Blank(values.Phone));
        await contacts.AddAsync(contact, cancellationToken).ConfigureAwait(false);
        return contact.Id;
    }

    private async Task<Guid> ExistingContactAsync(Guid existing, CancellationToken cancellationToken)
    {
        _ = await contacts.GetByIdAsync(existing, cancellationToken).ConfigureAwait(false)
            ?? throw new ValidationException([new ValidationFailure("contact_id", "The selected value does not exist.")]);
        return await members.AnyAsync(m => m.ContactId == existing, cancellationToken).ConfigureAwait(false)
            ? throw AssociationErrors.Conflict("associations.contact_already_registered", "This contact is already in the registry.")
            : existing;
    }

    private async Task UpdateContactAsync(Guid contactId, MemberFields values, CancellationToken cancellationToken)
    {
        if (values is { FirstName: null, LastName: null, CompanyName: null, Email: null, Phone: null })
        {
            return;
        }

        var contact = await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Contact not found.");
        contact.SetLegalProfile(contact.LegalType, Pick(values.CompanyName, contact.CompanyName), Pick(values.FirstName, contact.FirstName), Pick(values.LastName, contact.LastName));
        contact.SetChannels(Pick(values.Email, contact.Email), Pick(values.Phone, contact.Phone));
        contacts.Update(contact);
    }

    private async Task<Guid> FamilyAsync(Guid familyId, CancellationToken cancellationToken) =>
        await families.AnyAsync(f => f.Id == familyId, cancellationToken).ConfigureAwait(false)
            ? familyId
            : throw new ValidationException([new ValidationFailure("family_id", "The selected value does not exist.")]);

    private async Task ApplyAsync(AssociationMember member, MemberFields values, CancellationToken cancellationToken)
    {
        if (values.FamilyId is { } family)
        {
            member.FamilyId = family.Length == 0 ? null : await FamilyAsync(Guid.Parse(family), cancellationToken).ConfigureAwait(false);
        }

        member.Status = values.Status ?? member.Status;
        member.JoinedOn = Date(values.JoinedOn, member.JoinedOn);
        member.LeftOn = Date(values.LeftOn, member.LeftOn);
        member.BirthDateProtected = Seal(values.BirthDate, member.BirthDateProtected);
        member.BirthPlaceProtected = Seal(values.BirthPlace, member.BirthPlaceProtected);
        member.GenderProtected = Seal(values.Gender, member.GenderProtected);
        member.IdentityDocumentProtected = Seal(values.IdentityDocument, member.IdentityDocumentProtected);
        member.EmergencyContactProtected = Seal(values.EmergencyContact, member.EmergencyContactProtected);
        member.InternalNotesProtected = Seal(values.InternalNotes, member.InternalNotesProtected);
        if (await gate.CanSeeHealthAsync(cancellationToken).ConfigureAwait(false))
        {
            member.HealthNotesProtected = Seal(values.HealthNotes, member.HealthNotesProtected);
            member.AllergiesProtected = Seal(values.Allergies, member.AllergiesProtected);
        }

        // A new person is checked against the required fields even without values.
        if (values.CustomFields is not null || member.CreatedAt is null)
        {
            var json = await customFields
                .ValidateAsync(values.CustomFields ?? new Dictionary<string, System.Text.Json.JsonElement>(StringComparer.Ordinal), cancellationToken)
                .ConfigureAwait(false);
            member.CustomFieldsProtected = protector.Seal(json);
        }
    }
}
